using Aiyara.Database.Drivers;
using Aiyara.Database.Execution;
using Aiyara.Database.Schema;

namespace Aiyara.Database.Tests.unit;

public sealed class DatabaseDriverRegistryTests
{
    private readonly DatabaseDriverRegistry _sut = new();

    [Theory]
    [InlineData(DatabaseType.SqlServer)]
    [InlineData(DatabaseType.PostgreSQL)]
    [InlineData(DatabaseType.SQLite)]
    [InlineData(DatabaseType.MongoDB)]
    [InlineData(DatabaseType.Neo4j)]
    public void GetInspector_ReturnsNonNullForAllTypes(DatabaseType dbType)
    {
        ISchemaInspector result = _sut.GetInspector(dbType);
        Assert.NotNull(result);
    }

    [Theory]
    [InlineData(DatabaseType.SqlServer)]
    [InlineData(DatabaseType.PostgreSQL)]
    [InlineData(DatabaseType.SQLite)]
    [InlineData(DatabaseType.MongoDB)]
    [InlineData(DatabaseType.Neo4j)]
    public void GetExecutor_ReturnsNonNullForAllTypes(DatabaseType dbType)
    {
        IQueryExecutor result = _sut.GetExecutor(dbType);
        Assert.NotNull(result);
    }

    [Fact]
    public void GetInspector_SqlServer_ReturnsSqlServerDriver()
    {
        ISchemaInspector inspector = _sut.GetInspector(DatabaseType.SqlServer);
        Assert.IsType<SqlServerDriver>(inspector);
    }

    [Fact]
    public void GetExecutor_MongoDB_ReturnsMongoDbDriver()
    {
        IQueryExecutor executor = _sut.GetExecutor(DatabaseType.MongoDB);
        Assert.IsType<MongoDbDriver>(executor);
    }

    [Fact]
    public void GetInspector_ThrowsForUndefinedType()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _sut.GetInspector((DatabaseType)999));
    }
}