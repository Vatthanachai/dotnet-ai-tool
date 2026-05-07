using Aiyara.Cli.Commands.Db;
using Aiyara.Database;
using Aiyara.Database.Connections;

namespace Aiyara.Cli.Tests;

public sealed class DbRemoveCommandTests
{
    private readonly InMemoryConnectionStore _store = new();
    private readonly AesGcmCredentialProtector _protector = new();

    private async Task SeedAsync(string name)
    {
        await _store.SaveAsync(new DatabaseConnection
        {
            Name = name,
            DatabaseType = DatabaseType.SQLite,
            EncryptedConnectionString = _protector.Protect("Data Source=test.db")
        });
    }

    [Fact]
    public async Task Remove_ExistingConnection_Succeeds()
    {
        await SeedAsync("to-remove");
        RemoveCommand cmd = new(_store, name: "to-remove", confirmed: true);
        CommandResult result = await cmd.RunAsync();
        Assert.True(result.Success);
        Assert.Null(await _store.FindAsync("to-remove"));
    }

    [Fact]
    public async Task Remove_NonexistentConnection_Fails()
    {
        RemoveCommand cmd = new(_store, name: "ghost", confirmed: true);
        CommandResult result = await cmd.RunAsync();
        Assert.False(result.Success);
    }

    [Fact]
    public async Task Remove_WithoutConfirmation_DoesNotDelete()
    {
        await SeedAsync("keep-me");
        RemoveCommand cmd = new(_store, name: "keep-me", confirmed: false);
        CommandResult result = await cmd.RunAsync();
        Assert.False(result.Success);
        Assert.NotNull(await _store.FindAsync("keep-me")); // must still exist
    }
}