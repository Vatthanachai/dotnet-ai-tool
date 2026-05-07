using Aiyara.Database.Drivers;
using Aiyara.Database.Schema.Models;

namespace Aiyara.Database.Tests.integration;

/// <summary>
/// Integration tests for SQLite schema introspection. Uses in-process SQLite file.
/// </summary>
[Trait("Category", "Integration")]
public sealed class SqliteSchemaTests : IDisposable
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".db");

    public SqliteSchemaTests()
    {
        // Seed a SQLite file with a known schema via raw ADO.NET
        using Microsoft.Data.Sqlite.SqliteConnection conn = new($"Data Source={_dbPath}");
        conn.Open();
        using Microsoft.Data.Sqlite.SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE Products (
                ProductId INTEGER PRIMARY KEY,
                Name TEXT NOT NULL,
                Price REAL NOT NULL
            );
            """;
        cmd.ExecuteNonQuery();
    }

    public void Dispose()
    {
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        File.Delete(_dbPath);
    }

    [Fact]
    public async Task InspectFullAsync_ReturnsProductsTable()
    {
        SqliteDriver driver = new();
        SchemaSnapshot snapshot = await driver.InspectFullAsync($"Data Source={_dbPath}");
        Assert.Contains(snapshot.Entities, e => e.Name == "Products");
    }

    [Fact]
    public async Task InspectEntityAsync_ReturnsProductsFields()
    {
        SqliteDriver driver = new();
        SchemaEntity entity = await driver.InspectEntityAsync($"Data Source={_dbPath}", "Products");
        Assert.Contains(entity.Fields, f => f.Name == "ProductId" && f.IsPrimaryKey);
        Assert.Contains(entity.Fields, f => f.Name == "Name");
        Assert.Contains(entity.Fields, f => f.Name == "Price");
    }
}