using Aiyara.Database.Drivers;
using Aiyara.Database.Execution.Models;

namespace Aiyara.Database.Tests.integration;

[Trait("Category", "Integration")]
public sealed class SqlServerQueryTests
{
    private static readonly string? s_connectionString =
        Environment.GetEnvironmentVariable("AIYARA_TEST_SQLSERVER");

    [SkippableFact]
    public async Task ExecuteReadAsync_ReturnsRows()
    {
        Skip.If(s_connectionString is null, "AIYARA_TEST_SQLSERVER env var not set.");
        SqlServerDriver driver = new();
        PagedQueryResult result = await driver.ExecuteReadAsync(s_connectionString!, "SELECT TOP 5 * FROM INFORMATION_SCHEMA.TABLES");
        Assert.NotEmpty(result.Rows);
    }

    [SkippableFact]
    public async Task ExecuteReadAsync_RespectsPageSize()
    {
        Skip.If(s_connectionString is null, "AIYARA_TEST_SQLSERVER env var not set.");
        SqlServerDriver driver = new();
        PagedQueryResult result = await driver.ExecuteReadAsync(s_connectionString!, "SELECT * FROM INFORMATION_SCHEMA.COLUMNS", pageSize: 2);
        Assert.True(result.Rows.Count <= 2);
    }
}