using Aiyara.Database.Drivers;
using Aiyara.Database.Schema.Models;

namespace Aiyara.Database.Tests.integration;

[Trait("Category", "Integration")]
public sealed class PostgresSchemaTests
{
    private static readonly string? s_connectionString =
        Environment.GetEnvironmentVariable("AIYARA_TEST_POSTGRES");

    [SkippableFact]
    public async Task InspectFullAsync_ReturnsTablesFromDatabase()
    {
        Skip.If(s_connectionString is null, "AIYARA_TEST_POSTGRES env var not set.");
        PostgresDriver driver = new();
        SchemaSnapshot snapshot = await driver.InspectFullAsync(s_connectionString!);
        Assert.NotEmpty(snapshot.Entities);
    }

    [SkippableFact]
    public async Task InspectEntityAsync_ReturnsFieldsForTable()
    {
        Skip.If(s_connectionString is null, "AIYARA_TEST_POSTGRES env var not set.");
        PostgresDriver driver = new();
        SchemaSnapshot full = await driver.InspectFullAsync(s_connectionString!);
        SchemaEntity first = full.Entities.First();
        SchemaEntity entity = await driver.InspectEntityAsync(s_connectionString!, first.Name);
        Assert.NotEmpty(entity.Fields);
    }
}