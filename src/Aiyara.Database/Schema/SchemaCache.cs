using Aiyara.Database.Schema.Models;

namespace Aiyara.Database.Schema;

public sealed class SchemaCache
{
    private readonly Dictionary<string, SchemaSnapshot> _cache = [];

    public SchemaSnapshot? Get(string connectionName) =>
        _cache.GetValueOrDefault(connectionName);

    public void Set(string connectionName, SchemaSnapshot snapshot) =>
        _cache[connectionName] = snapshot;

    public void Invalidate(string connectionName) =>
        _cache.Remove(connectionName);

    public void InvalidateAll() =>
        _cache.Clear();
}