using Aiyara.Database.Drivers;
using Aiyara.Database.Schema.Models;

namespace Aiyara.Database.Tests.integration;

[Trait("Category", "Integration")]
public sealed class Neo4jSchemaTests
{
    private static readonly string? s_connectionString =
        Environment.GetEnvironmentVariable("AIYARA_TEST_NEO4J");

    [SkippableFact]
    public async Task InspectFullAsync_ReturnsNodeLabels()
    {
        Skip.If(s_connectionString is null, "AIYARA_TEST_NEO4J env var not set.");
        Neo4jDriver driver = new();
        SchemaSnapshot snapshot = await driver.InspectFullAsync(s_connectionString!);
        Assert.All(snapshot.Entities,
            e => Assert.True(e.EntityKind is SchemaEntityKind.NodeLabel or SchemaEntityKind.RelationshipType));
    }
}