using Aiyara.Cli.Commands.Db;
using Aiyara.Database;
using Aiyara.Database.Connections;

namespace Aiyara.Cli.Tests;

public sealed class DbEnableDisableCommandTests
{
    private readonly InMemoryConnectionStore _store = new();
    private readonly AesGcmCredentialProtector _protector = new();

    private async Task SeedAsync(string name, bool enabled)
    {
        await _store.SaveAsync(new DatabaseConnection
        {
            Name = name,
            DatabaseType = DatabaseType.SQLite,
            EncryptedConnectionString = _protector.Protect("Data Source=test.db"),
            IsEnabled = enabled
        });
    }

    [Fact]
    public async Task Disable_EnabledConnection_SetsDisabled()
    {
        await SeedAsync("active", enabled: true);
        EnableDisableCommand cmd = new(_store, name: "active", enable: false);
        CommandResult result = await cmd.RunAsync();
        Assert.True(result.Success);
        DatabaseConnection? conn = await _store.FindAsync("active");
        Assert.False(conn!.IsEnabled);
    }

    [Fact]
    public async Task Enable_DisabledConnection_SetsEnabled()
    {
        await SeedAsync("inactive", enabled: false);
        EnableDisableCommand cmd = new(_store, name: "inactive", enable: true);
        CommandResult result = await cmd.RunAsync();
        Assert.True(result.Success);
        DatabaseConnection? conn = await _store.FindAsync("inactive");
        Assert.True(conn!.IsEnabled);
    }

    [Fact]
    public async Task Enable_AlreadyEnabled_Idempotent()
    {
        await SeedAsync("already-on", enabled: true);
        EnableDisableCommand cmd = new(_store, name: "already-on", enable: true);
        CommandResult result = await cmd.RunAsync();
        Assert.True(result.Success);
        DatabaseConnection? conn = await _store.FindAsync("already-on");
        Assert.True(conn!.IsEnabled);
    }

    [Fact]
    public async Task Disable_NonexistentConnection_Fails()
    {
        EnableDisableCommand cmd = new(_store, name: "ghost", enable: false);
        CommandResult result = await cmd.RunAsync();
        Assert.False(result.Success);
    }
}