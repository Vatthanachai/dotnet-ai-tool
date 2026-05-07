using Aiyara.Cli.Commands.Db;
using Aiyara.Database;
using Aiyara.Database.Connections;

namespace Aiyara.Cli.Tests;

public sealed class DbListCommandTests
{
    private readonly InMemoryConnectionStore _store = new();
    private readonly AesGcmCredentialProtector _protector = new();

    private async Task SeedAsync(string name, DatabaseType type, bool enabled = true)
    {
        await _store.SaveAsync(new DatabaseConnection
        {
            Name = name,
            DatabaseType = type,
            EncryptedConnectionString = _protector.Protect($"Source={name}"),
            IsEnabled = enabled
        });
    }

    [Fact]
    public async Task List_EmptyStore_ReturnsSuccessWithNoEntries()
    {
        ListCommand cmd = new(_store);
        CommandResult result = await cmd.RunAsync();
        Assert.True(result.Success);
        IReadOnlyList<DatabaseConnection> entries = Assert.IsAssignableFrom<IReadOnlyList<DatabaseConnection>>(result.Data);
        Assert.Empty(entries);
    }

    [Fact]
    public async Task List_MultipleConnections_ReturnsAll()
    {
        await SeedAsync("db-one", DatabaseType.SQLite);
        await SeedAsync("db-two", DatabaseType.PostgreSQL);
        ListCommand cmd = new(_store);
        CommandResult result = await cmd.RunAsync();
        IReadOnlyList<DatabaseConnection> entries = Assert.IsAssignableFrom<IReadOnlyList<DatabaseConnection>>(result.Data);
        Assert.Equal(2, entries.Count);
    }

    [Fact]
    public async Task List_NeverExposesConnectionStringPlaintext()
    {
        await SeedAsync("secret-conn", DatabaseType.SqlServer);
        ListCommand cmd = new(_store);
        CommandResult result = await cmd.RunAsync();
        IReadOnlyList<DatabaseConnection> entries = Assert.IsAssignableFrom<IReadOnlyList<DatabaseConnection>>(result.Data);
        foreach (DatabaseConnection conn in entries)
        {
            // Result Data must not include decrypted connection strings
            Assert.DoesNotContain("Source=", System.Text.Encoding.UTF8.GetString(conn.EncryptedConnectionString));
        }
    }

    [Fact]
    public async Task List_ShowsEnabledStatus()
    {
        await SeedAsync("active", DatabaseType.SQLite, enabled: true);
        await SeedAsync("inactive", DatabaseType.MongoDB, enabled: false);
        ListCommand cmd = new(_store);
        CommandResult result = await cmd.RunAsync();
        IReadOnlyList<DatabaseConnection> entries = Assert.IsAssignableFrom<IReadOnlyList<DatabaseConnection>>(result.Data);
        Assert.Contains(entries, e => e.Name == "active" && e.IsEnabled);
        Assert.Contains(entries, e => e.Name == "inactive" && !e.IsEnabled);
    }
}