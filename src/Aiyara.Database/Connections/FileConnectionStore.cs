using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aiyara.Database.Connections;

public sealed class FileConnectionStore : IConnectionStore
{
    private static readonly JsonSerializerOptions s_jsonOptions = new()
    {
        WriteIndented = false,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly ICredentialProtector _protector;
    private readonly string _storePath;

    public FileConnectionStore(ICredentialProtector protector, string? storeDirectory = null)
    {
        _protector = protector;
        string dir = storeDirectory ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".aiyara");
        Directory.CreateDirectory(dir);
        _storePath = Path.Combine(dir, "connections.enc");
    }

    public async Task SaveAsync(DatabaseConnection connection)
    {
        List<PersistedEntry> entries = await LoadEntriesAsync();
        int idx = entries.FindIndex(e => e.Name == connection.Name);
        PersistedEntry entry = ToEntry(connection);
        if (idx >= 0)
        {
            entries[idx] = entry;
        }
        else
        {
            entries.Add(entry);
        }
        await WriteEntriesAsync(entries);
    }

    public async Task<DatabaseConnection?> FindAsync(string name)
    {
        List<PersistedEntry> entries = await LoadEntriesAsync();
        PersistedEntry? match = entries.Find(e => e.Name == name);
        return match is null ? null : FromEntry(match);
    }

    public async Task<IReadOnlyList<DatabaseConnection>> ListAsync()
    {
        List<PersistedEntry> entries = await LoadEntriesAsync();
        return entries.ConvertAll(FromEntry);
    }

    public async Task RemoveAsync(string name)
    {
        List<PersistedEntry> entries = await LoadEntriesAsync();
        entries.RemoveAll(e => e.Name == name);
        await WriteEntriesAsync(entries);
    }

    private async Task<List<PersistedEntry>> LoadEntriesAsync()
    {
        if (!File.Exists(_storePath))
        {
            return [];
        }
        byte[] encrypted = await File.ReadAllBytesAsync(_storePath);
        string json = _protector.Unprotect(encrypted);
        return JsonSerializer.Deserialize<List<PersistedEntry>>(json, s_jsonOptions) ?? [];
    }

    private async Task WriteEntriesAsync(List<PersistedEntry> entries)
    {
        string json = JsonSerializer.Serialize(entries, s_jsonOptions);
        byte[] encrypted = _protector.Protect(json);
        await File.WriteAllBytesAsync(_storePath, encrypted);
    }

    private static PersistedEntry ToEntry(DatabaseConnection conn) => new(
        conn.Name,
        conn.DatabaseType,
        conn.EncryptedConnectionString,
        conn.LastVerifiedUtc,
        conn.IsEnabled);

    private static DatabaseConnection FromEntry(PersistedEntry e) => new()
    {
        Name = e.Name,
        DatabaseType = e.DatabaseType,
        EncryptedConnectionString = e.EncryptedConnectionString,
        LastVerifiedUtc = e.LastVerifiedUtc,
        IsEnabled = e.IsEnabled
    };

    private sealed record PersistedEntry(
        string Name,
        DatabaseType DatabaseType,
        byte[] EncryptedConnectionString,
        DateTimeOffset? LastVerifiedUtc,
        bool IsEnabled);
}