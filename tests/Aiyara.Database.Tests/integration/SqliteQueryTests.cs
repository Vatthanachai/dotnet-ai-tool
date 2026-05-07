using Aiyara.Database.Drivers;
using Aiyara.Database.Execution.Models;

namespace Aiyara.Database.Tests.integration;

public sealed class SqliteQueryTests : IDisposable
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".db");
    private readonly string _connectionString;

    public SqliteQueryTests()
    {
        _connectionString = $"Data Source={_dbPath}";
        using Microsoft.Data.Sqlite.SqliteConnection conn = new(_connectionString);
        conn.Open();
        using Microsoft.Data.Sqlite.SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE Items (Id INTEGER PRIMARY KEY, Name TEXT NOT NULL);
            INSERT INTO Items VALUES (1, 'Alpha');
            INSERT INTO Items VALUES (2, 'Beta');
            INSERT INTO Items VALUES (3, 'Gamma');
            """;
        cmd.ExecuteNonQuery();
    }

    public void Dispose()
    {
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        File.Delete(_dbPath);
    }

    [Fact]
    public async Task ExecuteReadAsync_ReturnsRows()
    {
        SqliteDriver driver = new();
        PagedQueryResult result = await driver.ExecuteReadAsync(_connectionString, "SELECT * FROM Items ORDER BY Id");
        Assert.Equal(3, result.Rows.Count);
        Assert.Equal("Alpha", result.Rows[0]["Name"]);
    }

    [Fact]
    public async Task ExecuteReadAsync_RespectsPageSize()
    {
        SqliteDriver driver = new();
        PagedQueryResult result = await driver.ExecuteReadAsync(_connectionString, "SELECT * FROM Items ORDER BY Id", pageSize: 2);
        Assert.Equal(2, result.Rows.Count);
        Assert.True(result.HasMorePages);
    }

    [Fact]
    public async Task ExecuteWriteAsync_ReturnsAffectedRowCount()
    {
        SqliteDriver driver = new();
        int affected = await driver.ExecuteWriteAsync(_connectionString, "INSERT INTO Items VALUES (4, 'Delta')");
        Assert.Equal(1, affected);
    }
}