using Aiyara.Cli.Commands.Db;
using Aiyara.Database.Schema;
using Aiyara.Database.Schema.Models;

namespace Aiyara.Cli.Tests;

public sealed class DbCacheCommandTests
{
    private readonly SchemaCache _cache = new();

    private void SeedCache(params string[] names)
    {
        foreach (string name in names)
        {
            _cache.Set(name, new SchemaSnapshot
            {
                ConnectionName = name,
                CapturedUtc = DateTimeOffset.UtcNow,
                Entities = []
            });
        }
    }

    [Fact]
    public async Task InvalidateSingle_RemovesOnlyTargetEntry()
    {
        SeedCache("db1", "db2");
        CacheCommand cmd = new(_cache, connectionName: "db1", invalidateAll: false);
        CommandResult result = await cmd.RunAsync();
        Assert.True(result.Success);
        Assert.Null(_cache.Get("db1"));
        Assert.NotNull(_cache.Get("db2"));
    }

    [Fact]
    public async Task InvalidateAll_ClearsEveryEntry()
    {
        SeedCache("db1", "db2", "db3");
        CacheCommand cmd = new(_cache, connectionName: null, invalidateAll: true);
        CommandResult result = await cmd.RunAsync();
        Assert.True(result.Success);
        Assert.Null(_cache.Get("db1"));
        Assert.Null(_cache.Get("db2"));
        Assert.Null(_cache.Get("db3"));
    }

    [Fact]
    public async Task InvalidateSingle_EmptyCache_StillSucceeds()
    {
        CacheCommand cmd = new(_cache, connectionName: "nonexistent", invalidateAll: false);
        CommandResult result = await cmd.RunAsync();
        Assert.True(result.Success);
    }
}