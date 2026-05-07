using Aiyara.Database.Schema;

namespace Aiyara.Database.Tests.unit;

public sealed class QueryLanguageSelectorTests
{
    private readonly QueryLanguageSelector _sut = new();

    [Theory]
    [InlineData(DatabaseType.SqlServer, "T-SQL")]
    [InlineData(DatabaseType.PostgreSQL, "PostgreSQL")]
    [InlineData(DatabaseType.SQLite, "SQLite")]
    [InlineData(DatabaseType.MongoDB, "MQL")]
    [InlineData(DatabaseType.Neo4j, "Cypher")]
    public void GetLanguageLabel_ContainsExpectedKeyword(DatabaseType dbType, string keyword)
    {
        string label = _sut.GetLanguageLabel(dbType);
        Assert.Contains(keyword, label, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void GetLanguageLabel_AllFiveTypesReturnDistinctLabels()
    {
        DatabaseType[] all = [DatabaseType.SqlServer, DatabaseType.PostgreSQL, DatabaseType.SQLite, DatabaseType.MongoDB, DatabaseType.Neo4j];
        string[] labels = all.Select(_sut.GetLanguageLabel).ToArray();
        Assert.Equal(labels.Length, labels.Distinct().Count());
    }

    [Fact]
    public void GetLanguageLabel_ThrowsForUnknownType()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _sut.GetLanguageLabel((DatabaseType)999));
    }
}