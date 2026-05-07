using Aiyara.Database.Execution;
using Aiyara.Database.Execution.Models;
using Aiyara.Database.Schema;
using Aiyara.Database.Schema.Models;
using Microsoft.Data.SqlClient;

namespace Aiyara.Database.Drivers;

public sealed class SqlServerDriver : ISchemaInspector, IQueryExecutor
{
    public async Task<SchemaSnapshot> InspectFullAsync(string connectionString, CancellationToken ct = default)
    {
        await using SqlConnection conn = new(connectionString);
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
        await using SqlConnection conn = new(connectionString);
        await conn.OpenAsync(ct);
        return await InspectTableAsync(conn, entityName, ct);
    }

    public async Task<PagedQueryResult> ExecuteReadAsync(string connectionString, string statement, int pageSize = 20, CancellationToken ct = default)
    {
        await using SqlConnection conn = new(connectionString);
        await conn.OpenAsync(ct);
        await using SqlCommand cmd = new(statement, conn);
        await using SqlDataReader reader = await cmd.ExecuteReaderAsync(ct);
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
        await using SqlConnection conn = new(connectionString);
        await conn.OpenAsync(ct);
        await using SqlCommand cmd = new(statement, conn);
        return await cmd.ExecuteNonQueryAsync(ct);
    }

    private static async Task<List<string>> GetTableNamesAsync(SqlConnection conn, CancellationToken ct)
    {
        const string sql = """
            SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES
            WHERE TABLE_TYPE = 'BASE TABLE' AND TABLE_SCHEMA = 'dbo'
            ORDER BY TABLE_NAME;
            """;
        List<string> names = [];
        await using SqlCommand cmd = new(sql, conn);
        await using SqlDataReader reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            names.Add(reader.GetString(0));
        }
        return names;
    }

    private static async Task<SchemaEntity> InspectTableAsync(SqlConnection conn, string tableName, CancellationToken ct)
    {
        const string colSql = """
            SELECT c.COLUMN_NAME, c.DATA_TYPE, c.CHARACTER_MAXIMUM_LENGTH,
                   c.IS_NULLABLE, c.COLUMN_DEFAULT,
                   CASE WHEN pk.COLUMN_NAME IS NOT NULL THEN 1 ELSE 0 END AS IS_PK
            FROM INFORMATION_SCHEMA.COLUMNS c
            LEFT JOIN (
                SELECT ku.TABLE_NAME, ku.COLUMN_NAME
                FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc
                JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE ku
                    ON tc.CONSTRAINT_NAME = ku.CONSTRAINT_NAME
                WHERE tc.CONSTRAINT_TYPE = 'PRIMARY KEY'
            ) pk ON c.TABLE_NAME = pk.TABLE_NAME AND c.COLUMN_NAME = pk.COLUMN_NAME
            WHERE c.TABLE_NAME = @t
            ORDER BY c.ORDINAL_POSITION;
            """;

        List<SchemaField> fields = [];
        await using SqlCommand cmd = new(colSql, conn);
        cmd.Parameters.AddWithValue("@t", tableName);
        await using SqlDataReader reader = await cmd.ExecuteReaderAsync(ct);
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
                IsPrimaryKey = reader.GetInt32(5) == 1,
                DefaultValue = reader.IsDBNull(4) ? null : reader.GetString(4)
            });
        }
        return new SchemaEntity { Name = tableName, EntityKind = SchemaEntityKind.Table, Fields = fields };
    }
}