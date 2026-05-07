using Aiyara.Database;
using Aiyara.Database.Connections;

namespace Aiyara.Cli.Commands.Db;

public sealed class RegisterCommand(
    IConnectionStore store,
    ICredentialProtector protector,
    string name,
    DatabaseType dbType,
    string connectionString)
{
    public async Task<CommandResult> RunAsync(CancellationToken ct = default)
    {
        try
        {
            DatabaseConnection.ValidateName(name);
        }
        catch (ArgumentException ex)
        {
            return CommandResult.Fail(ex.Message);
        }

        DatabaseConnection? existing = await store.FindAsync(name);
        if (existing is not null)
        {
            return CommandResult.Fail($"A connection named \"{name}\" already exists. Use remove first.");
        }

        byte[] encrypted = protector.Protect(connectionString);
        DatabaseConnection connection = new()
        {
            Name = name,
            DatabaseType = dbType,
            EncryptedConnectionString = encrypted,
            LastVerifiedUtc = DateTimeOffset.UtcNow
        };

        await store.SaveAsync(connection);
        return CommandResult.Ok($"✓ Connection \"{name}\" registered ({dbType})");
    }
}