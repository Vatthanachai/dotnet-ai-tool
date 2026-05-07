using Aiyara.Database.Drivers;
using Aiyara.Database.Execution.Models;

namespace Aiyara.Database.Tests.integration;

[Trait("Category", "Integration")]
public sealed class PostgresQueryTests
{
    private static readonly string? s_connectionString =
        Environment.GetEnvironmentVariable("AIYARA_TEST_POSTGRES");

    [SkippableFact]
    public async Task ExecuteReadAsync_ReturnsRows()
    {
        Skip.If(s_connectionString is null, "AIYARA_TEST_POSTGRES env var not set.");
        PostgresDriver driver = new();
        PagedQueryResult result = await driver.ExecuteReadAsync(s_connectionString!, "SELECT table_name FROM information_schema.tables LIMIT 5");
        Assert.NotEmpty(result.Rows);
    }

    [SkippableFact]
    public async Task ExecuteReadAsync_RespectsPageSize()
    {
        Skip.If(s_connectionString is null, "AIYARA_TEST_POSTGRES env var not set.");
        PostgresDriver driver = new();
        PagedQueryResult result = await driver.ExecuteReadAsync(s_connectionString!, "SELECT column_name FROM information_schema.columns", pageSize: 3);
        Assert.True(result.Rows.Count <= 3);
    }
}