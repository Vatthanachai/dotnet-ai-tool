namespace Aiyara.Database.Schema;

public sealed class QueryLanguageSelector
{
    public string GetLanguageLabel(DatabaseType dbType) => dbType switch
    {
        DatabaseType.SqlServer => "T-SQL (Microsoft SQL Server dialect)",
        DatabaseType.PostgreSQL => "SQL (PostgreSQL dialect)",
        DatabaseType.SQLite => "SQL (SQLite dialect)",
        DatabaseType.MongoDB => "MQL (MongoDB Query Language)",
        DatabaseType.Neo4j => "Cypher (Neo4j graph query language)",
        _ => throw new ArgumentOutOfRangeException(nameof(dbType), dbType, "Unknown database type.")
    };
}