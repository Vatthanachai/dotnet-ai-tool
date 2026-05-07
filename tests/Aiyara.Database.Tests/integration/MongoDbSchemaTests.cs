using Aiyara.Database.Drivers;
using Aiyara.Database.Schema.Models;

namespace Aiyara.Database.Tests.integration;

[Trait("Category", "Integration")]
public sealed class MongoDbSchemaTests
{
    private static readonly string? s_connectionString =
        Environment.GetEnvironmentVariable("AIYARA_TEST_MONGODB");

    [SkippableFact]
    public async Task InspectFullAsync_ReturnsCollections()
    {
        Skip.If(s_connectionString is null, "AIYARA_TEST_MONGODB env var not set.");
        MongoDbDriver driver = new();
        SchemaSnapshot snapshot = await driver.InspectFullAsync(s_connectionString!);
        Assert.All(snapshot.Entities, e => Assert.Equal(SchemaEntityKind.Collection, e.EntityKind));
    }
}