using Aiyara.Database.Drivers;
using Aiyara.Database.Schema;
using Aiyara.Database.Schema.Models;

namespace Aiyara.Database.Tests.integration;

[Trait("Category", "Integration")]
public sealed class MongoDbQueryGenerationTests
{
    private static readonly string? s_connectionString =
        Environment.GetEnvironmentVariable("AIYARA_TEST_MONGODB");

    [SkippableFact]
    public async Task SchemaContextBuilder_ForMongoDB_IncludesMQLLabel()
    {
        Skip.If(s_connectionString is null, "AIYARA_TEST_MONGODB env var not set.");
        MongoDbDriver driver = new();
        SchemaSnapshot snapshot = await driver.InspectFullAsync(s_connectionString!);
        SchemaContextBuilder builder = new();
        string context = builder.Build(snapshot, DatabaseType.MongoDB);
        Assert.Contains("MQL", context, StringComparison.OrdinalIgnoreCase);
    }
}