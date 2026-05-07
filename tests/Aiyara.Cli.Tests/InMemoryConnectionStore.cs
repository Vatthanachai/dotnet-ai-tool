using Aiyara.Database.Connections;

namespace Aiyara.Cli.Tests;

internal sealed class InMemoryConnectionStore : IConnectionStore
{
    private readonly Dictionary<string, DatabaseConnection> _store = [];

    public Task SaveAsync(DatabaseConnection connection)
    {
        _store[connection.Name] = connection;
        return Task.CompletedTask;
    }

    public Task<DatabaseConnection?> FindAsync(string name) =>
        Task.FromResult(_store.GetValueOrDefault(name));

    public Task<IReadOnlyList<DatabaseConnection>> ListAsync() =>
        Task.FromResult<IReadOnlyList<DatabaseConnection>>(_store.Values.ToList());

    public Task RemoveAsync(string name)
    {
        _store.Remove(name);
        return Task.CompletedTask;
    }
}