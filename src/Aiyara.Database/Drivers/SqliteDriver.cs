using Aiyara.Database.Execution;
using Aiyara.Database.Execution.Models;
using Aiyara.Database.Schema;
using Aiyara.Database.Schema.Models;
using Microsoft.Data.Sqlite;

namespace Aiyara.Database.Drivers;

public sealed class SqliteDriver : ISchemaInspector, IQueryExecutor
{
    public async Task<SchemaSnapshot> InspectFullAsync(string connectionString, CancellationToken ct = default)
    {
        await using SqliteConnection conn = new(connectionString);
        await conn.OpenAsync(ct);

        List<SchemaEntity> entities = [];
        List<string> tableNames = await GetTableNamesAsync(conn, ct);

        foreach (string tableName in tableNames)
        {
            entities.Add(await InspectTableAsync(conn, tableName, ct));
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
        await using SqliteConnection conn = new(connectionString);
        await conn.OpenAsync(ct);
        return await InspectTableAsync(conn, entityName, ct);
    }

    public async Task<PagedQueryResult> ExecuteReadAsync(string connectionString, string statement, int pageSize = 20, CancellationToken ct = default)
    {
        await using SqliteConnection conn = new(connectionString);
        await conn.OpenAsync(ct);
        await using SqliteCommand cmd = new(statement, conn);
        await using SqliteDataReader reader = await cmd.ExecuteReaderAsync(ct);

        List<IReadOnlyDictionary<string, object?>> rows = [];
        while (rows.Count < pageSize && await reader.ReadAsync(ct))
        {
            Dictionary<string, object?> row = [];
            for (int i = 0; i < reader.FieldCount; i++)
            {
                row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
            }
            rows.Add(row);
        }
        bool hasMore = rows.Count == pageSize && await reader.ReadAsync(ct);

        return new PagedQueryResult
        {
            Rows = rows,
            PageNumber = 1,
            PageSize = pageSize,
            HasMorePages = hasMore
        };
    }

    public async Task<int> ExecuteWriteAsync(string connectionString, string statement, CancellationToken ct = default)
    {
        await using SqliteConnection conn = new(connectionString);
        await conn.OpenAsync(ct);
        await using SqliteCommand cmd = new(statement, conn);
        return await cmd.ExecuteNonQueryAsync(ct);
    }

    private static async Task<List<string>> GetTableNamesAsync(SqliteConnection conn, CancellationToken ct)
    {
        List<string> names = [];
        await using SqliteCommand cmd = new(
            "SELECT name FROM sqlite_master WHERE type='table' AND name NOT LIKE 'sqlite_%' ORDER BY name;",
            conn);
        await using SqliteDataReader reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            names.Add(reader.GetString(0));
        }
        return names;
    }

    private static async Task<SchemaEntity> InspectTableAsync(SqliteConnection conn, string tableName, CancellationToken ct)
    {
        List<SchemaField> fields = [];
        await using SqliteCommand cmd = new($"PRAGMA table_info(\"{tableName}\");", conn);
        await using SqliteDataReader reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            fields.Add(new SchemaField
            {
                Name = reader.GetString(1),
                DataType = reader.GetString(2),
                IsNullable = reader.GetInt32(3) == 0,
                IsPrimaryKey = reader.GetInt32(5) > 0,
                DefaultValue = reader.IsDBNull(4) ? null : reader.GetString(4)
            });
        }

        return new SchemaEntity
        {
            Name = tableName,
            EntityKind = SchemaEntityKind.Table,
            Fields = fields
        };
    }
}