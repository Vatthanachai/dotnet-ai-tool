using Aiyara.Database.Connections;

namespace Aiyara.Database.Tests.unit;

public sealed class FileConnectionStoreTests : IDisposable
{
    private readonly string _tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
    private readonly AesGcmCredentialProtector _protector = new();
    private readonly FileConnectionStore _sut;

    public FileConnectionStoreTests()
    {
        Directory.CreateDirectory(_tempDir);
        _sut = new FileConnectionStore(_protector, _tempDir);
    }

    public void Dispose() => Directory.Delete(_tempDir, recursive: true);

    private DatabaseConnection MakeConnection(string name, DatabaseType type = DatabaseType.SQLite) =>
        new()
        {
            Name = name,
            DatabaseType = type,
            EncryptedConnectionString = _protector.Protect($"Data Source={name}.db")
        };

    [Fact]
    public async Task SaveAsync_ThenFindAsync_ReturnsConnection()
    {
        DatabaseConnection conn = MakeConnection("my-db");
        await _sut.SaveAsync(conn);
        DatabaseConnection? found = await _sut.FindAsync("my-db");
        Assert.NotNull(found);
        Assert.Equal("my-db", found.Name);
    }

    [Fact]
    public async Task FindAsync_UnknownName_ReturnsNull()
    {
        DatabaseConnection? result = await _sut.FindAsync("nonexistent");
        Assert.Null(result);
    }

    [Fact]
    public async Task ListAsync_ReturnsAllSaved()
    {
        await _sut.SaveAsync(MakeConnection("db-one"));
        await _sut.SaveAsync(MakeConnection("db-two"));
        IReadOnlyList<DatabaseConnection> all = await _sut.ListAsync();
        Assert.Equal(2, all.Count);
    }

    [Fact]
    public async Task RemoveAsync_DeletesConnection()
    {
        await _sut.SaveAsync(MakeConnection("to-delete"));
        await _sut.RemoveAsync("to-delete");
        Assert.Null(await _sut.FindAsync("to-delete"));
    }

    [Fact]
    public async Task SaveAsync_DuplicateName_Overwrites()
    {
        await _sut.SaveAsync(MakeConnection("dup", DatabaseType.SQLite));
        await _sut.SaveAsync(MakeConnection("dup", DatabaseType.PostgreSQL));
        DatabaseConnection? found = await _sut.FindAsync("dup");
        Assert.Equal(DatabaseType.PostgreSQL, found!.DatabaseType);
    }

    [Fact]
    public async Task StorageFile_DoesNotContainPlaintextConnectionString()
    {
        await _sut.SaveAsync(MakeConnection("secret-db"));
        string[] files = Directory.GetFiles(_tempDir);
        Assert.Single(files);
        string raw = await File.ReadAllTextAsync(files[0]);
        Assert.DoesNotContain("secret-db.db", raw); // plaintext conn string must not appear
    }

    [Fact]
    public async Task SaveAsync_DatabaseTypePreserved()
    {
        await _sut.SaveAsync(MakeConnection("neo-conn", DatabaseType.Neo4j));
        DatabaseConnection? found = await _sut.FindAsync("neo-conn");
        Assert.Equal(DatabaseType.Neo4j, found!.DatabaseType);
    }
}