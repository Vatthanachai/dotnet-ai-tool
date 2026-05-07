using Aiyara.Database.Drivers;
using Aiyara.Database.Schema;
using Aiyara.Database.Schema.Models;

namespace Aiyara.Database.Tests.integration;

[Trait("Category", "Integration")]
public sealed class Neo4jQueryGenerationTests
{
    private static readonly string? s_connectionString =
        Environment.GetEnvironmentVariable("AIYARA_TEST_NEO4J");

    [SkippableFact]
    public async Task SchemaContextBuilder_ForNeo4j_IncludesCypherLabel()
    {
        Skip.If(s_connectionString is null, "AIYARA_TEST_NEO4J env var not set.");
        Neo4jDriver driver = new();
        SchemaSnapshot snapshot = await driver.InspectFullAsync(s_connectionString!);
        SchemaContextBuilder builder = new();
        string context = builder.Build(snapshot, DatabaseType.Neo4j);
        Assert.Contains("Cypher", context, StringComparison.OrdinalIgnoreCase);
    }
}