using Aiyara.Database.Connections;

namespace Aiyara.Cli.Commands.Db;

public sealed class EnableDisableCommand(IConnectionStore store, string name, bool enable)
{
    public async Task<CommandResult> RunAsync(CancellationToken ct = default)
    {
        DatabaseConnection? existing = await store.FindAsync(name);
        if (existing is null)
        {
            return CommandResult.Fail($"No connection named \"{name}\" found.");
        }

        DatabaseConnection updated = existing with { IsEnabled = enable };
        await store.SaveAsync(updated);
        string action = enable ? "enabled" : "disabled";
        return CommandResult.Ok($"✓ Connection \"{name}\" {action}.");
    }
}