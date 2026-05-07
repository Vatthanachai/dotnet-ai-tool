using Aiyara.Cli.Commands.Db;
using Aiyara.Database;
using Aiyara.Database.Connections;

namespace Aiyara.Cli.Tests;

public sealed class DbRegisterCommandTests
{
    private readonly InMemoryConnectionStore _store = new();
    private readonly AesGcmCredentialProtector _protector = new();

    [Fact]
    public async Task Register_ValidArgs_StoresConnection()
    {
        RegisterCommand cmd = new(_store, _protector,
            name: "mydb", dbType: DatabaseType.SQLite,
            connectionString: "Data Source=app.db");

        CommandResult result = await cmd.RunAsync();

        Assert.True(result.Success);
        Assert.NotNull(await _store.FindAsync("mydb"));
    }

    [Fact]
    public async Task Register_InvalidName_Fails()
    {
        RegisterCommand cmd = new(_store, _protector,
            name: "bad name!", dbType: DatabaseType.SQLite,
            connectionString: "Data Source=app.db");

        CommandResult result = await cmd.RunAsync();

        Assert.False(result.Success);
        Assert.Null(await _store.FindAsync("bad name!"));
    }

    [Fact]
    public async Task Register_SuccessMessage_ContainsNameAndType()
    {
        RegisterCommand cmd = new(_store, _protector,
            name: "pgdb", dbType: DatabaseType.PostgreSQL,
            connectionString: "Host=localhost;Database=test");

        CommandResult result = await cmd.RunAsync();

        Assert.Contains("pgdb", result.Message);
        Assert.Contains("PostgreSQL", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Register_StoredCredentials_NotPlaintext()
    {
        string connectionString = "Server=secret;Password=TopSecret123";
        RegisterCommand cmd = new(_store, _protector,
            name: "secret-db", dbType: DatabaseType.SqlServer,
            connectionString: connectionString);

        await cmd.RunAsync();

        DatabaseConnection? conn = await _store.FindAsync("secret-db");
        Assert.NotNull(conn);
        // The encrypted bytes must not literally contain the plaintext
        string encoded = System.Text.Encoding.UTF8.GetString(conn!.EncryptedConnectionString);
        Assert.DoesNotContain("TopSecret123", encoded);
    }
}