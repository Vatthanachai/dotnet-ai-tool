using Aiyara.Database.Connections;

namespace Aiyara.Cli.Commands.Db;

public sealed class RemoveCommand(IConnectionStore store, string name, bool confirmed)
{
    public async Task<CommandResult> RunAsync(CancellationToken ct = default)
    {
        if (!confirmed)
        {
            return CommandResult.Fail("Removal cancelled. Pass --yes to confirm non-interactively.");
        }

        DatabaseConnection? existing = await store.FindAsync(name);
        if (existing is null)
        {
            return CommandResult.Fail($"No connection named \"{name}\" found.");
        }

        await store.RemoveAsync(name);
        return CommandResult.Ok($"✓ Connection \"{name}\" removed.");
    }
}