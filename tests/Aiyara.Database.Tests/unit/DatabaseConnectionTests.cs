using Aiyara.Database.Connections;

namespace Aiyara.Database.Tests.unit;

public sealed class DatabaseConnectionTests
{
    [Theory]
    [InlineData("my-db")]
    [InlineData("abc")]
    [InlineData("A1B2C3")]
    [InlineData("a-b-c-1-2-3")]
    [InlineData("UPPERCASE")]
    public void ValidateName_AcceptsValidNames(string name)
    {
        var ex = Record.Exception(() => DatabaseConnection.ValidateName(name));
        Assert.Null(ex);
    }

    [Theory]
    [InlineData("")]
    [InlineData("has space")]
    [InlineData("has.dot")]
    [InlineData("has_underscore")]
    [InlineData("has@symbol")]
    public void ValidateName_RejectsInvalidNames(string name)
    {
        Assert.Throws<ArgumentException>(() => DatabaseConnection.ValidateName(name));
    }

    [Fact]
    public void ValidateName_RejectsNameExceeding64Chars()
    {
        string tooLong = new('a', 65);
        Assert.Throws<ArgumentException>(() => DatabaseConnection.ValidateName(tooLong));
    }

    [Fact]
    public void ValidateName_Accepts64CharName()
    {
        string exactly64 = new('a', 64);
        var ex = Record.Exception(() => DatabaseConnection.ValidateName(exactly64));
        Assert.Null(ex);
    }

    [Fact]
    public void DatabaseConnection_DefaultIsEnabled_True()
    {
        DatabaseConnection conn = new()
        {
            Name = "test",
            DatabaseType = DatabaseType.SQLite,
            EncryptedConnectionString = [1, 2, 3]
        };
        Assert.True(conn.IsEnabled);
    }

    [Fact]
    public void DatabaseConnection_LastVerifiedUtc_DefaultNull()
    {
        DatabaseConnection conn = new()
        {
            Name = "test",
            DatabaseType = DatabaseType.PostgreSQL,
            EncryptedConnectionString = [1, 2, 3]
        };
        Assert.Null(conn.LastVerifiedUtc);
    }
}