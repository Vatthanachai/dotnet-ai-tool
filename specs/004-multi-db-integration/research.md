# Research: Multi-Database Integration & Schema-Aware Assistance

**Feature**: 004-multi-db-integration | **Date**: 2026-05-07

---

## Decision 1: Database Driver Selection

**Decision**: Use official first-party or de-facto-standard drivers for each database type.

| Database | Driver NuGet | Schema Introspection API |
|----------|-------------|--------------------------|
| SQL Server | `Microsoft.Data.SqlClient` | `INFORMATION_SCHEMA` views + `sys.*` catalog views |
| PostgreSQL | `Npgsql` | `information_schema` + `pg_catalog` |
| SQLite | `Microsoft.Data.Sqlite` | `PRAGMA table_info()`, `sqlite_master` |
| MongoDB | `MongoDB.Driver` | `ListCollections()` + `$jsonSchema` validator introspection |
| Neo4j | `Neo4j.Driver` | `CALL db.schema.visualization()`, `CALL db.labels()`, `CALL db.relationshipTypes()` |

**Rationale**: Official and de-facto drivers have the most complete schema introspection
support, active maintenance, and .NET 10 compatibility. Alternatives (Dapper, EF Core
scaffolding) add abstraction layers that obscure driver-level schema APIs.

**Alternatives considered**: EF Core's `DbContext.Database.GetDbConnection()` approach —
rejected because it requires a configured EF model before introspection, which is circular
for the "inspect unknown schema" use case.

---

## Decision 2: Credential Encryption Strategy

**Decision**: AES-256-GCM with a per-machine key derived from a stable machine identifier,
stored in the user profile directory (`~/.aiyara/connections.enc`).

- On Windows: use `ProtectedData.Protect` (DPAPI) for key wrapping — tied to the Windows
  user account automatically.
- On Linux/macOS: derive a wrapping key from machine-id + user-id + a fixed application
  salt using HKDF-SHA256; store the encrypted file in `~/.aiyara/`.
- The file is encrypted at rest; the plaintext connection string never touches disk
  except during in-process decryption.

**Rationale**: DPAPI is the standard Windows approach for user-scoped secrets without a
secrets manager dependency. Cross-platform fallback avoids a hard Windows dependency while
maintaining acceptable security for a developer tool.

**Alternatives considered**:
- `dotnet user-secrets` — scoped to projects, not user-global; rejected.
- OS Keychain (Windows Credential Manager / macOS Keychain / libsecret) — too many
  platform-specific P/Invoke surfaces; rejected for v1 in favour of a single
  cross-platform encrypted file.

---

## Decision 3: Schema Cache Design

**Decision**: In-memory `Dictionary<string, SchemaSnapshot>` keyed by connection display
name, populated lazily on first schema-requiring request, invalidated explicitly or on
connection removal. No TTL — session-scoped only.

- Full schema load triggered by `aiyara db describe <name>` command.
- Lazy partial load: when the assistant needs schema context for a query, only the
  referenced table/collection is fetched if not already cached.
- Explicit invalidation: `aiyara db cache invalidate <name>` clears the snapshot for
  a connection.

**Rationale**: Schema rarely changes during a developer session. A TTL adds clock
complexity for no practical benefit. Explicit invalidation gives the developer control.

**Alternatives considered**: SQLite-backed disk cache — adds persistence complexity and
stale-schema risk across sessions; rejected for v1.

---

## Decision 4: Large Schema Handling

**Decision**: Lazy per-entity introspection. When the assistant needs schema context:

1. Check cache — return if present.
2. If not cached, introspect only the referenced entity (table/collection/node label).
3. Cache the entity-level result and mark the full schema as partially loaded.
4. Full schema load (all entities) only on explicit `describe` command.

**Rationale**: A schema with thousands of tables would make every assistant response slow
and consume significant memory if fully loaded eagerly. Lazy loading serves the common case
(developer works on a small set of entities) efficiently.

**Alternatives considered**: Load only the top-N most-recently-used tables — introduces
LRU complexity without clear benefit over lazy on-demand; rejected.

---

## Decision 5: Non-Interactive Environment Detection

**Decision**: Detect using `Console.IsInputRedirected`. When `true`:

- All write-operation execution is denied automatically without prompting.
- Read-only queries may be pre-authorised via `--execute` flag; otherwise denied.
- The tool prints a machine-readable error to stderr with a reason code.

**Rationale**: CI pipelines and piped invocations must never block waiting for input.
Defaulting to deny (rather than auto-approve) is the safe choice for a tool that touches
live databases.

**Alternatives considered**: Separate `--non-interactive` flag — rejected because the
OS-level detection is authoritative and requiring the caller to pass a flag is error-prone.

---

## Decision 6: MTP Assumption Resolution

**Decision**: "MTP" in the original feature description is treated as extraneous noise
(Option C — database-only scope). No MCP transport layer is added for database access.

**Rationale**: The feature description's database capability is complete and self-contained
without a protocol transport layer. Adding MCP integration increases scope significantly
and belongs to Feature 003 if needed. The simplicity principle (Principle V) supports
this scoping decision.

**Follow-up**: If the MTP/MCP integration is required, a new spec (Feature 005) should
extend Feature 003's MCP architecture to expose `Aiyara.Database` as an MCP tool provider.

---

## Decision 7: Query Language Auto-Detection

**Decision**: The database type is known at registration time and stored with the
connection record. The assistant selects the query language deterministically:

| Registered Type | Query Language |
|----------------|---------------|
| `sqlserver` | T-SQL |
| `postgres` | Standard SQL (PostgreSQL dialect) |
| `sqlite` | Standard SQL (SQLite dialect) |
| `mongodb` | MQL (MongoDB Query Language) |
| `neo4j` | Cypher |

No runtime detection needed — the developer declares the type at registration.

**Rationale**: Auto-detecting dialect from the connection string is fragile. Explicit
registration-time declaration is reliable and matches how developers think about their
databases.
