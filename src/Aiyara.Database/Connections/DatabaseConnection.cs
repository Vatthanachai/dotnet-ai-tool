using System.Text.RegularExpressions;

namespace Aiyara.Database.Connections;

public sealed record DatabaseConnection
{
    private static readonly Regex s_validName = new(@"^[a-zA-Z0-9\-]{1,64}$", RegexOptions.Compiled);

    public required string Name { get; init; }
    public required DatabaseType DatabaseType { get; init; }
    public required byte[] EncryptedConnectionString { get; init; }
    public DateTimeOffset? LastVerifiedUtc { get; init; }
    public bool IsEnabled { get; init; } = true;

    public static void ValidateName(string name)
    {
        if (!s_validName.IsMatch(name))
        {
            throw new ArgumentException(
                "Connection name must be 1–64 alphanumeric characters or hyphens.", nameof(name));
        }
    }
}