using Aiyara.Database.Schema;

namespace Aiyara.Cli.Commands.Db;

public sealed class CacheCommand(SchemaCache cache, string? connectionName, bool invalidateAll)
{
    public Task<CommandResult> RunAsync(CancellationToken ct = default)
    {
        if (invalidateAll)
        {
            cache.InvalidateAll();
            return Task.FromResult(CommandResult.Ok("Schema cache cleared for all connections."));
        }

        cache.Invalidate(connectionName ?? string.Empty);
        return Task.FromResult(CommandResult.Ok($"Schema cache cleared for \"{connectionName}\"."));
    }
}