using Aiyara.Database.Drivers;
using Aiyara.Database.Execution.Models;

namespace Aiyara.Database.Tests.integration;

[Trait("Category", "Integration")]
public sealed class MongoDbQueryTests
{
    private static readonly string? s_connectionString =
        Environment.GetEnvironmentVariable("AIYARA_TEST_MONGODB");

    [SkippableFact]
    public async Task ExecuteReadAsync_ReturnsDocuments()
    {
        Skip.If(s_connectionString is null, "AIYARA_TEST_MONGODB env var not set.");
        MongoDbDriver driver = new();
        // Requires a collection named "test" in the target DB
        string statement = """{"collection":"test","filter":{}}""";
        PagedQueryResult result = await driver.ExecuteReadAsync(s_connectionString!, statement);
        Assert.NotNull(result);
    }
}