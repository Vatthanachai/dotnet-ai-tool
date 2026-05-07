using Aiyara.Database.Execution;
using Aiyara.Database.Execution.Models;
using Aiyara.Database.Schema;
using Aiyara.Database.Schema.Models;
using Npgsql;

namespace Aiyara.Database.Drivers;

public sealed class PostgresDriver : ISchemaInspector, IQueryExecutor
{
    public async Task<SchemaSnapshot> InspectFullAsync(string connectionString, CancellationToken ct = default)
    {
        await using NpgsqlConnection conn = new(connectionString);
        await conn.OpenAsync(ct);
        List<string> tableNames = await GetTableNamesAsync(conn, ct);
        List<SchemaEntity> entities = [];
        foreach (string name in tableNames)
        {
            entities.Add(await InspectTableAsync(conn, name, ct));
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
        await using NpgsqlConnection conn = new(connectionString);
        await conn.OpenAsync(ct);
        return await InspectTableAsync(conn, entityName, ct);
    }

    public async Task<PagedQueryResult> ExecuteReadAsync(string connectionString, string statement, int pageSize = 20, CancellationToken ct = default)
    {
        await using NpgsqlConnection conn = new(connectionString);
        await conn.OpenAsync(ct);
        await using NpgsqlCommand cmd = new(statement, conn);
        await using NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(ct);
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
        return new PagedQueryResult { Rows = rows, PageNumber = 1, PageSize = pageSize, HasMorePages = hasMore };
    }

    public async Task<int> ExecuteWriteAsync(string connectionString, string statement, CancellationToken ct = default)
    {
        await using NpgsqlConnection conn = new(connectionString);
        await conn.OpenAsync(ct);
        await using NpgsqlCommand cmd = new(statement, conn);
        return await cmd.ExecuteNonQueryAsync(ct);
    }

    private static async Task<List<string>> GetTableNamesAsync(NpgsqlConnection conn, CancellationToken ct)
    {
        const string sql = """
            SELECT table_name FROM information_schema.tables
            WHERE table_schema = 'public' AND table_type = 'BASE TABLE'
            ORDER BY table_name;
            """;
        List<string> names = [];
        await using NpgsqlCommand cmd = new(sql, conn);
        await using NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            names.Add(reader.GetString(0));
        }
        return names;
    }

    private static async Task<SchemaEntity> InspectTableAsync(NpgsqlConnection conn, string tableName, CancellationToken ct)
    {
        const string colSql = """
            SELECT c.column_name, c.udt_name, c.character_maximum_length,
                   c.is_nullable, c.column_default,
                   CASE WHEN pk.column_name IS NOT NULL THEN true ELSE false END AS is_pk
            FROM information_schema.columns c
            LEFT JOIN (
                SELECT ku.column_name
                FROM information_schema.table_constraints tc
                JOIN information_schema.key_column_usage ku
                    ON tc.constraint_name = ku.constraint_name
                WHERE tc.constraint_type = 'PRIMARY KEY' AND tc.table_name = @t
            ) pk ON c.column_name = pk.column_name
            WHERE c.table_name = @t AND c.table_schema = 'public'
            ORDER BY c.ordinal_position;
            """;

        List<SchemaField> fields = [];
        await using NpgsqlCommand cmd = new(colSql, conn);
        cmd.Parameters.AddWithValue("t", tableName);
        await using NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            string dataType = reader.GetString(1);
            if (!reader.IsDBNull(2))
            {
                dataType += $"({reader.GetValue(2)})";
            }
            fields.Add(new SchemaField
            {
                Name = reader.GetString(0),
                DataType = dataType,
                IsNullable = reader.GetString(3) == "YES",
                IsPrimaryKey = reader.GetBoolean(5),
                DefaultValue = reader.IsDBNull(4) ? null : reader.GetString(4)
            });
        }
        return new SchemaEntity { Name = tableName, EntityKind = SchemaEntityKind.Table, Fields = fields };
    }
}