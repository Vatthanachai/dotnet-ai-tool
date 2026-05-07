using Aiyara.Database.Execution;
using Aiyara.Database.Execution.Models;
using Aiyara.Database.Schema;
using Aiyara.Database.Schema.Models;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Aiyara.Database.Drivers;

public sealed class MongoDbDriver : ISchemaInspector, IQueryExecutor
{
    public async Task<SchemaSnapshot> InspectFullAsync(string connectionString, CancellationToken ct = default)
    {
        (MongoClient client, string dbName) = ParseConnectionString(connectionString);
        IMongoDatabase db = client.GetDatabase(dbName);
        List<string> collectionNames = await GetCollectionNamesAsync(db, ct);
        List<SchemaEntity> entities = [];
        foreach (string name in collectionNames)
        {
            entities.Add(await InspectCollectionAsync(db, name, ct));
        }
        return new SchemaSnapshot
        {
            ConnectionName = connectionString,
            CapturedUtc = DateTimeOffset.UtcNow,
            IsPartial = false,
            Entities = entities
        };
    }

    public async Task<SchemaEntity> InspectEntityAsync(string connectionString, string entityName, CancellationToken ct = default)
    {
        (MongoClient client, string dbName) = ParseConnectionString(connectionString);
        IMongoDatabase db = client.GetDatabase(dbName);
        return await InspectCollectionAsync(db, entityName, ct);
    }

    public async Task<PagedQueryResult> ExecuteReadAsync(string connectionString, string statement, int pageSize = 20, CancellationToken ct = default)
    {
        // statement expected to be JSON: { "collection": "...", "filter": {...} }
        (MongoClient client, string dbName) = ParseConnectionString(connectionString);
        IMongoDatabase db = client.GetDatabase(dbName);
        BsonDocument parsed = BsonDocument.Parse(statement);
        string collectionName = parsed["collection"].AsString;
        BsonDocument filter = parsed.Contains("filter") ? parsed["filter"].AsBsonDocument : new BsonDocument();
        IMongoCollection<BsonDocument> coll = db.GetCollection<BsonDocument>(collectionName);
        List<BsonDocument> docs = await coll.Find(filter).Limit(pageSize + 1).ToListAsync(ct);
        bool hasMore = docs.Count > pageSize;
        if (hasMore)
        {
            docs.RemoveAt(docs.Count - 1);
        }
        List<IReadOnlyDictionary<string, object?>> rows = docs.ConvertAll(d =>
            (IReadOnlyDictionary<string, object?>)d.Elements.ToDictionary(
                e => e.Name,
                e => (object?)e.Value.ToString()));
        return new PagedQueryResult { Rows = rows, PageNumber = 1, PageSize = pageSize, HasMorePages = hasMore };
    }

    public async Task<int> ExecuteWriteAsync(string connectionString, string statement, CancellationToken ct = default)
    {
        // statement expected to be JSON: { "collection": "...", "operation": "insert|delete|update", "document": {...}, "filter": {...} }
        (MongoClient client, string dbName) = ParseConnectionString(connectionString);
        IMongoDatabase db = client.GetDatabase(dbName);
        BsonDocument parsed = BsonDocument.Parse(statement);
        string collectionName = parsed["collection"].AsString;
        string operation = parsed["operation"].AsString.ToLowerInvariant();
        IMongoCollection<BsonDocument> coll = db.GetCollection<BsonDocument>(collectionName);
        return operation switch
        {
            "insert" => await InsertAsync(coll, parsed["document"].AsBsonDocument, ct),
            "delete" => await DeleteAsync(coll, parsed["filter"].AsBsonDocument, ct),
            "update" => await UpdateAsync(coll, parsed["filter"].AsBsonDocument, parsed["update"].AsBsonDocument, ct),
            _ => throw new ArgumentException($"Unsupported MongoDB operation: {operation}")
        };
    }

    private static async Task<int> InsertAsync(IMongoCollection<BsonDocument> coll, BsonDocument doc, CancellationToken ct)
    {
        await coll.InsertOneAsync(doc, cancellationToken: ct);
        return 1;
    }

    private static async Task<int> DeleteAsync(IMongoCollection<BsonDocument> coll, BsonDocument filter, CancellationToken ct)
    {
        DeleteResult result = await coll.DeleteManyAsync(filter, ct);
        return (int)result.DeletedCount;
    }

    private static async Task<int> UpdateAsync(IMongoCollection<BsonDocument> coll, BsonDocument filter, BsonDocument update, CancellationToken ct)
    {
        UpdateResult result = await coll.UpdateManyAsync(filter, update, cancellationToken: ct);
        return (int)result.ModifiedCount;
    }

    private static async Task<List<string>> GetCollectionNamesAsync(IMongoDatabase db, CancellationToken ct)
    {
        IAsyncCursor<string> cursor = await db.ListCollectionNamesAsync(cancellationToken: ct);
        return await cursor.ToListAsync(ct);
    }

    private static async Task<SchemaEntity> InspectCollectionAsync(IMongoDatabase db, string collectionName, CancellationToken ct)
    {
        // Sample first document to infer field names and types
        IMongoCollection<BsonDocument> coll = db.GetCollection<BsonDocument>(collectionName);
        BsonDocument? sample = await coll.Find(FilterDefinition<BsonDocument>.Empty).Limit(1).FirstOrDefaultAsync(ct);
        List<SchemaField> fields = [];
        if (sample is not null)
        {
            foreach (BsonElement element in sample.Elements)
            {
                fields.Add(new SchemaField
                {
                    Name = element.Name,
                    DataType = element.Value.BsonType.ToString(),
                    IsNullable = true,
                    IsPrimaryKey = element.Name == "_id"
                });
            }
        }
        return new SchemaEntity { Name = collectionName, EntityKind = SchemaEntityKind.Collection, Fields = fields };
    }

    private static (MongoClient Client, string DbName) ParseConnectionString(string connectionString)
    {
        MongoUrl url = new(connectionString);
        MongoClient client = new(url);
        string dbName = url.DatabaseName ?? "test";
        return (client, dbName);
    }
}