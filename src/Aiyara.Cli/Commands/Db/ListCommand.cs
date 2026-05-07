using Aiyara.Database.Connections;

namespace Aiyara.Cli.Commands.Db;

public sealed class ListCommand(IConnectionStore store)
{
    public async Task<CommandResult> RunAsync(CancellationToken ct = default)
    {
        IReadOnlyList<DatabaseConnection> connections = await store.ListAsync();
        return CommandResult.Ok($"Found {connections.Count} connection(s).", connections);
    }
}