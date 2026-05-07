using Aiyara.Database.Drivers;
using Aiyara.Database.Execution.Models;

namespace Aiyara.Database.Tests.integration;

[Trait("Category", "Integration")]
public sealed class Neo4jQueryTests
{
    private static readonly string? s_connectionString =
        Environment.GetEnvironmentVariable("AIYARA_TEST_NEO4J");

    [SkippableFact]
    public async Task ExecuteReadAsync_ReturnsCypherResults()
    {
        Skip.If(s_connectionString is null, "AIYARA_TEST_NEO4J env var not set.");
        Neo4jDriver driver = new();
        PagedQueryResult result = await driver.ExecuteReadAsync(s_connectionString!, "MATCH (n) RETURN labels(n) AS labels LIMIT 5");
        Assert.NotNull(result);
    }
}