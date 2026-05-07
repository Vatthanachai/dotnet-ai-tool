namespace Aiyara.Database;

public enum DatabaseType
{
    SqlServer,
    PostgreSQL,
    SQLite,
    MongoDB,
    Neo4j
}

public enum SchemaEntityKind
{
    Table,
    Collection,
    NodeLabel,
    RelationshipType
}

public enum RelationshipKind
{
    ForeignKey,
    EmbeddedDocument,
    GraphEdge
}

public enum QueryOperationType
{
    Read,
    Write
}

public enum ConsentStatus
{
    Pending,
    Approved,
    Denied
}