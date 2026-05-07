using Aiyara.Database.Execution;
using Aiyara.Database.Schema;

namespace Aiyara.Database.Drivers;

public sealed class DatabaseDriverRegistry
{
    private readonly SqlServerDriver _sqlServer = new();
    private readonly PostgresDriver _postgres = new();
    private readonly SqliteDriver _sqlite = new();
    private readonly MongoDbDriver _mongo = new();
    private readonly Neo4jDriver _neo4j = new();

    public ISchemaInspector GetInspector(DatabaseType dbType) => dbType switch
    {
        DatabaseType.SqlServer => _sqlServer,
        DatabaseType.PostgreSQL => _postgres,
        DatabaseType.SQLite => _sqlite,
        DatabaseType.MongoDB => _mongo,
        DatabaseType.Neo4j => _neo4j,
        _ => throw new ArgumentOutOfRangeException(nameof(dbType), dbType, "Unknown database type.")
    };

    public IQueryExecutor GetExecutor(DatabaseType dbType) => dbType switch
    {
        DatabaseType.SqlServer => _sqlServer,
        DatabaseType.PostgreSQL => _postgres,
        DatabaseType.SQLite => _sqlite,
        DatabaseType.MongoDB => _mongo,
        DatabaseType.Neo4j => _neo4j,
        _ => throw new ArgumentOutOfRangeException(nameof(dbType), dbType, "Unknown database type.")
    };
}