# Data Model: Multi-Database Integration & Schema-Aware Assistance

**Feature**: 004-multi-db-integration | **Date**: 2026-05-07

---

## Entities

### DatabaseConnection

Persisted to `~/.aiyara/connections.enc` (AES-256-GCM encrypted JSON array).

| Field | Type | Notes |
|-------|------|-------|
| `Name` | `string` | Developer-supplied display name. Unique key. |
| `DatabaseType` | `DatabaseType` enum | `SqlServer`, `PostgreSQL`, `SQLite`, `MongoDB`, `Neo4j` |
| `EncryptedConnectionString` | `byte[]` | AES-256-GCM ciphertext. Never stored in plaintext. |
| `LastVerifiedUtc` | `DateTimeOffset?` | Timestamp of last successful connectivity check. `null` if never verified. |
| `IsEnabled` | `bool` | `true` by default. Disabled connections are ignored in all operations. |

**Validation rules**:
- `Name` MUST be non-empty, alphanumeric + hyphens only, ≤64 chars.
- `DatabaseType` MUST match one of the five supported enum values.
- `EncryptedConnectionString` MUST decrypt to a non-empty string before storage is committed.

---

### SchemaSnapshot

In-memory only. Not persisted. Keyed by `DatabaseConnection.Name` in session cache.

| Field | Type | Notes |
|-------|------|-------|
| `ConnectionName` | `string` | FK to `DatabaseConnection.Name` |
| `CapturedUtc` | `DateTimeOffset` | When the snapshot was taken |
| `IsPartial` | `bool` | `true` if only some entities have been loaded (lazy load) |
| `Entities` | `IReadOnlyList<SchemaEntity>` | Tables, collections, or node labels |

---

### SchemaEntity

One table (relational), collection (MongoDB), or node label/relationship type (Neo4j).

| Field | Type | Notes |
|-------|------|-------|
| `Name` | `string` | Table/collection/label name |
| `EntityKind` | `SchemaEntityKind` enum | `Table`, `Collection`, `NodeLabel`, `RelationshipType` |
| `Fields` | `IReadOnlyList<SchemaField>` | Columns, document properties, or node properties |
| `Relationships` | `IReadOnlyList<SchemaRelationship>` | FK references, embedded doc paths, or graph edges |
| `Indexes` | `IReadOnlyList<SchemaIndex>` | Index names + indexed fields |

---

### SchemaField

| Field | Type | Notes |
|-------|------|-------|
| `Name` | `string` | Column/property/attribute name |
| `DataType` | `string` | Native type string from the database (e.g., `nvarchar(100)`, `ObjectId`) |
| `IsNullable` | `bool` | |
| `IsPrimaryKey` | `bool` | |
| `DefaultValue` | `string?` | Raw default expression as returned by the DB, if any |

---

### SchemaRelationship

| Field | Type | Notes |
|-------|------|-------|
| `Name` | `string` | FK constraint name, embedded field path, or relationship type name |
| `RelationshipKind` | `RelationshipKind` enum | `ForeignKey`, `EmbeddedDocument`, `GraphEdge` |
| `FromEntity` | `string` | Source entity name |
| `ToEntity` | `string` | Target entity name |
| `FromFields` | `IReadOnlyList<string>` | Source field(s) |
| `ToFields` | `IReadOnlyList<string>` | Target field(s) |

---

### QueryExecutionRequest

Transient — created per execution attempt, not persisted.

| Field | Type | Notes |
|-------|------|-------|
| `ConnectionName` | `string` | Target connection |
| `StatementText` | `string` | Exact query text shown to developer for consent |
| `OperationType` | `QueryOperationType` enum | `Read`, `Write` |
| `ConsentStatus` | `ConsentStatus` enum | `Pending`, `Approved`, `Denied` |
| `ExecutedUtc` | `DateTimeOffset?` | Set on execution; `null` if denied |
| `Result` | `PagedQueryResult?` | `null` if denied or error |
| `ErrorMessage` | `string?` | Database error text, if execution failed |

---

### PagedQueryResult

| Field | Type | Notes |
|-------|------|-------|
| `Rows` | `IReadOnlyList<IReadOnlyDictionary<string, object?>>` | Column name → value map per row |
| `PageNumber` | `int` | 1-based |
| `PageSize` | `int` | Rows per page (default 20) |
| `TotalRowCount` | `long?` | `null` if total count was not fetched (opt-in) |
| `HasMorePages` | `bool` | `true` if additional rows exist beyond this page |

---

## Enumerations

```
DatabaseType    : SqlServer | PostgreSQL | SQLite | MongoDB | Neo4j
SchemaEntityKind: Table | Collection | NodeLabel | RelationshipType
RelationshipKind: ForeignKey | EmbeddedDocument | GraphEdge
QueryOperationType: Read | Write
ConsentStatus   : Pending | Approved | Denied
```

---

## Key Interfaces (Library Contracts)

```
ISchemaInspector
  Task<SchemaSnapshot> InspectFullAsync(string connectionString, CancellationToken ct)
  Task<SchemaEntity>   InspectEntityAsync(string connectionString, string entityName, CancellationToken ct)

IQueryExecutor
  Task<PagedQueryResult> ExecuteReadAsync(string connectionString, string statement,
                                          int pageSize, CancellationToken ct)
  Task<int>              ExecuteWriteAsync(string connectionString, string statement,
                                           CancellationToken ct)

IConnectionStore
  Task                        SaveAsync(DatabaseConnection connection)
  Task<DatabaseConnection?>   FindAsync(string name)
  Task<IReadOnlyList<DatabaseConnection>> ListAsync()
  Task                        RemoveAsync(string name)

ICredentialProtector
  byte[]  Protect(string plaintext)
  string  Unprotect(byte[] ciphertext)
```

Each driver (`SqlServerDriver`, `PostgresDriver`, `SqliteDriver`, `MongoDriver`,
`Neo4jDriver`) implements both `ISchemaInspector` and `IQueryExecutor`.
A `DatabaseDriverRegistry` resolves the correct driver from `DatabaseType`.
