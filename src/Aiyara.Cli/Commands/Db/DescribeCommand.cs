using Aiyara.Database.Connections;
using Aiyara.Database.Schema;
using Aiyara.Database.Schema.Models;

namespace Aiyara.Cli.Commands.Db;

public sealed class DescribeCommand(
    IConnectionStore store,
    SchemaCache cache,
    string name,
    string? entityFilter = null,
    bool invalidateCache = false)
{
    public async Task<CommandResult> RunAsync(CancellationToken ct = default)
    {
        DatabaseConnection? conn = await store.FindAsync(name);
        if (conn is null)
        {
            return CommandResult.Fail($"No connection named \"{name}\" found.");
        }
        if (!conn.IsEnabled)
        {
            return CommandResult.Fail($"Connection \"{name}\" is disabled. Enable it first with `aiyara db enable {name}`.");
        }

        if (invalidateCache)
        {
            cache.Invalidate(name);
        }

        SchemaSnapshot? snapshot = cache.Get(name);
        if (snapshot is null)
        {
            // Live inspection deferred to driver layer; return cached-miss signal so CLI can
            // invoke the appropriate driver. For now return success with null snapshot so
            // callers know to trigger live inspection.
            return CommandResult.Ok($"Schema for \"{name}\" not cached. Run with a live connection to populate.", null);
        }

        if (entityFilter is not null)
        {
            SchemaEntity? entity = snapshot.Entities.FirstOrDefault(
                e => string.Equals(e.Name, entityFilter, StringComparison.OrdinalIgnoreCase));
            if (entity is null)
            {
                return CommandResult.Fail($"Entity \"{entityFilter}\" not found in cached schema for \"{name}\".");
            }
            return CommandResult.Ok($"Entity \"{entityFilter}\" from \"{name}\".", entity);
        }

        return CommandResult.Ok($"Schema for \"{name}\" ({snapshot.Entities.Count} entities).", snapshot);
    }
}