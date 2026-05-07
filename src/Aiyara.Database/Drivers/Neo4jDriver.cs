using Aiyara.Database.Execution;
using Aiyara.Database.Execution.Models;
using Aiyara.Database.Schema;
using Aiyara.Database.Schema.Models;
using Neo4j.Driver;

namespace Aiyara.Database.Drivers;

public sealed class Neo4jDriver : ISchemaInspector, IQueryExecutor
{
    public async Task<SchemaSnapshot> InspectFullAsync(string connectionString, CancellationToken ct = default)
    {
        using IDriver driver = CreateDriver(connectionString);
        List<SchemaEntity> entities = [];
        await using IAsyncSession session = driver.AsyncSession();

        // Node labels
        IResultCursor labelResult = await session.RunAsync("CALL db.labels() YIELD label RETURN label ORDER BY label");
        List<string> labels = [];
        while (await labelResult.FetchAsync())
        {
            labels.Add(labelResult.Current["label"].As<string>());
        }
        foreach (string label in labels)
        {
            entities.Add(await InspectNodeLabelAsync(session, label));
        }

        // Relationship types
        IResultCursor relResult = await session.RunAsync("CALL db.relationshipTypes() YIELD relationshipType RETURN relationshipType ORDER BY relationshipType");
        while (await relResult.FetchAsync())
        {
            string relType = relResult.Current["relationshipType"].As<string>();
            entities.Add(new SchemaEntity { Name = relType, EntityKind = SchemaEntityKind.RelationshipType });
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
        using IDriver driver = CreateDriver(connectionString);
        await using IAsyncSession session = driver.AsyncSession();
        return await InspectNodeLabelAsync(session, entityName);
    }

    public async Task<PagedQueryResult> ExecuteReadAsync(string connectionString, string statement, int pageSize = 20, CancellationToken ct = default)
    {
        using IDriver driver = CreateDriver(connectionString);
        await using IAsyncSession session = driver.AsyncSession();
        IResultCursor cursor = await session.RunAsync(statement);
        List<IReadOnlyDictionary<string, object?>> rows = [];
        while (rows.Count < pageSize && await cursor.FetchAsync())
        {
            rows.Add(cursor.Current.Values.ToDictionary(
                kv => kv.Key,
                kv => (object?)kv.Value?.ToString()));
        }
        bool hasMore = rows.Count == pageSize && await cursor.FetchAsync();
        return new PagedQueryResult { Rows = rows, PageNumber = 1, PageSize = pageSize, HasMorePages = hasMore };
    }

    public async Task<int> ExecuteWriteAsync(string connectionString, string statement, CancellationToken ct = default)
    {
        using IDriver driver = CreateDriver(connectionString);
        await using IAsyncSession session = driver.AsyncSession();
        IResultCursor cursor = await session.RunAsync(statement);
        IResultSummary summary = await cursor.ConsumeAsync();
        return summary.Counters.NodesCreated + summary.Counters.NodesDeleted +
               summary.Counters.RelationshipsCreated + summary.Counters.RelationshipsDeleted +
               summary.Counters.PropertiesSet;
    }

    private static async Task<SchemaEntity> InspectNodeLabelAsync(IAsyncSession session, string label)
    {
        // Sample one node to infer property names
        IResultCursor cursor = await session.RunAsync(
            $"MATCH (n:`{label}`) RETURN n LIMIT 1");
        List<SchemaField> fields = [];
        if (await cursor.FetchAsync())
        {
            INode node = cursor.Current["n"].As<INode>();
            foreach (KeyValuePair<string, object> prop in node.Properties)
            {
                fields.Add(new SchemaField
                {
                    Name = prop.Key,
                    DataType = prop.Value?.GetType().Name ?? "Unknown",
                    IsNullable = true,
                    IsPrimaryKey = false
                });
            }
        }
        return new SchemaEntity { Name = label, EntityKind = SchemaEntityKind.NodeLabel, Fields = fields };
    }

    private static IDriver CreateDriver(string connectionString)
    {
        // Expected format: bolt://user:pass@host:port
        Uri uri = new(connectionString);
        string user = uri.UserInfo.Split(':')[0];
        string pass = uri.UserInfo.Contains(':') ? uri.UserInfo[(uri.UserInfo.IndexOf(':') + 1)..] : string.Empty;
        return GraphDatabase.Driver($"{uri.Scheme}://{uri.Host}:{uri.Port}", AuthTokens.Basic(user, pass));
    }
}