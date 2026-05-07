using Aiyara.Cli.Commands.Db;
using Aiyara.Database;
using Aiyara.Database.Connections;
using Aiyara.Database.Schema;
using Aiyara.Database.Schema.Models;

namespace Aiyara.Cli.Tests;

public sealed class DbDescribeCommandTests
{
    private readonly InMemoryConnectionStore _store = new();
    private readonly AesGcmCredentialProtector _protector = new();
    private readonly SchemaCache _cache = new();

    private async Task SeedAsync(string name, DatabaseType type = DatabaseType.SQLite)
    {
        await _store.SaveAsync(new DatabaseConnection
        {
            Name = name,
            DatabaseType = type,
            EncryptedConnectionString = _protector.Protect($"Data Source={name}.db")
        });
    }

    private static SchemaSnapshot MakeSnapshot(string connectionName) =>
        new()
        {
            ConnectionName = connectionName,
            CapturedUtc = DateTimeOffset.UtcNow,
            IsPartial = false,
            Entities =
            [
                new SchemaEntity
                {
                    Name = "Orders",
                    EntityKind = SchemaEntityKind.Table,
                    Fields =
                    [
                        new SchemaField { Name = "OrderId", DataType = "int", IsPrimaryKey = true },
                        new SchemaField { Name = "Amount", DataType = "decimal", IsNullable = false }
                    ]
                }
            ]
        };

    [Fact]
    public async Task Describe_UnknownConnection_Fails()
    {
        DescribeCommand cmd = new(_store, _cache, name: "ghost");
        CommandResult result = await cmd.RunAsync();
        Assert.False(result.Success);
    }

    [Fact]
    public async Task Describe_WithCachedSnapshot_ReturnsCachedData()
    {
        await SeedAsync("mydb");
        _cache.Set("mydb", MakeSnapshot("mydb"));
        DescribeCommand cmd = new(_store, _cache, name: "mydb");
        CommandResult result = await cmd.RunAsync();
        Assert.True(result.Success);
        SchemaSnapshot snap = Assert.IsType<SchemaSnapshot>(result.Data);
        Assert.Contains(snap.Entities, e => e.Name == "Orders");
    }

    [Fact]
    public async Task Describe_InvalidateCache_ClearsEntry()
    {
        await SeedAsync("mydb");
        _cache.Set("mydb", MakeSnapshot("mydb"));
        DescribeCommand cmd = new(_store, _cache, name: "mydb", invalidateCache: true);
        await cmd.RunAsync();
        // Cache should be cleared — snapshot no longer served from cache
        Assert.Null(_cache.Get("mydb"));
    }

    [Fact]
    public async Task Describe_DisabledConnection_Fails()
    {
        await _store.SaveAsync(new DatabaseConnection
        {
            Name = "disabled-db",
            DatabaseType = DatabaseType.SQLite,
            EncryptedConnectionString = _protector.Protect("Data Source=x.db"),
            IsEnabled = false
        });
        DescribeCommand cmd = new(_store, _cache, name: "disabled-db");
        CommandResult result = await cmd.RunAsync();
        Assert.False(result.Success);
    }
}