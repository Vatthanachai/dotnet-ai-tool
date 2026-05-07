using Aiyara.Database.Drivers;
using Aiyara.Database.Schema.Models;

namespace Aiyara.Database.Tests.integration;

/// <summary>
/// Integration tests for SQL Server schema introspection.
/// Requires live SQL Server instance. Set AIYARA_TEST_SQLSERVER env var to connection string.
/// Skip via: dotnet test --filter "Category!=Integration"
/// </summary>
[Trait("Category", "Integration")]
public sealed class SqlServerSchemaTests
{
    private static readonly string? s_connectionString =
        Environment.GetEnvironmentVariable("AIYARA_TEST_SQLSERVER");

    [SkippableFact]
    public async Task InspectFullAsync_ReturnsTablesFromDatabase()
    {
        Skip.If(s_connectionString is null, "AIYARA_TEST_SQLSERVER env var not set.");
        SqlServerDriver driver = new();
        SchemaSnapshot snapshot = await driver.InspectFullAsync(s_connectionString!);
        Assert.NotEmpty(snapshot.Entities);
        Assert.All(snapshot.Entities, e => Assert.False(string.IsNullOrWhiteSpace(e.Name)));
    }

    [SkippableFact]
    public async Task InspectEntityAsync_ReturnsFieldsForTable()
    {
        Skip.If(s_connectionString is null, "AIYARA_TEST_SQLSERVER env var not set.");
        SqlServerDriver driver = new();
        SchemaSnapshot full = await driver.InspectFullAsync(s_connectionString!);
        SchemaEntity first = full.Entities.First(e => e.EntityKind == SchemaEntityKind.Table);
        SchemaEntity entity = await driver.InspectEntityAsync(s_connectionString!, first.Name);
        Assert.NotEmpty(entity.Fields);
    }
}