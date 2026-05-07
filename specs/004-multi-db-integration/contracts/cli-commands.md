# CLI Contracts: `aiyara db` Subcommand Group

**Feature**: 004-multi-db-integration | **Date**: 2026-05-07

All commands follow the global Aiyara CLI conventions:
- Human-readable output to `stdout` by default.
- `--json` flag switches to machine-readable JSON output (same data, different format).
- Errors and diagnostics to `stderr`.
- Exit code 0 on success, non-zero on error.

---

## `aiyara db register`

Register a new database connection.

```
aiyara db register <name>
    --type <sqlserver|postgres|sqlite|mongodb|neo4j>
    --connection-string <str>
    [--json]
```

**Arguments**:
- `<name>` — Display name for the connection. Alphanumeric and hyphens only, ≤64 chars.

**Options**:
- `--type` — Required. One of the five supported database types.
- `--connection-string` — Required. The connection string. Accept via flag or
  `AIYARA_DB_CONNECTION_STRING` environment variable (env var takes lower precedence
  than flag).

**Behaviour**:
1. Validate name format and uniqueness.
2. Attempt connection to verify credentials.
3. On success: encrypt and persist. Print confirmation.
4. On failure: print error with reason. Nothing is stored.

**Success output (human)**:
```
✓ Connection "mydb" registered (SQL Server — localhost:1433)
```

**Success output (--json)**:
```json
{ "name": "mydb", "type": "sqlserver", "host": "localhost:1433", "verified": true }
```

---

## `aiyara db list`

List all registered connections with reachability status.

```
aiyara db list [--json]
```

**Behaviour**: Pings each registered connection. Reports current reachability status.
Credentials are never included in output.

**Success output (human)**:
```
NAME        TYPE        HOST               STATUS    ENABLED
mydb        SQL Server  localhost:1433     ✓ online  yes
analytics   PostgreSQL  db.internal:5432   ✗ offline yes
local       SQLite      ~/data/app.db      ✓ online  no (disabled)
```

**Success output (--json)**:
```json
[
  { "name": "mydb", "type": "sqlserver", "host": "localhost:1433",
    "reachable": true, "enabled": true },
  ...
]
```

---

## `aiyara db remove`

Remove a registered connection and its cached schema data.

```
aiyara db remove <name> [--json]
```

**Behaviour**: Prompts for confirmation in interactive mode. In non-interactive mode
(`--yes` flag required to proceed).

```
aiyara db remove <name> [--yes] [--json]
```

---

## `aiyara db enable` / `aiyara db disable`

Enable or disable a connection without removing its registration.

```
aiyara db enable  <name> [--json]
aiyara db disable <name> [--json]
```

---

## `aiyara db describe`

Inspect and display the schema of a registered database.

```
aiyara db describe <name> [--entity <entity-name>] [--invalidate-cache] [--json]
```

**Options**:
- `--entity` — Optional. Describe a single table/collection/node label only.
- `--invalidate-cache` — Force a fresh introspection, ignoring any cached snapshot.

**Success output (human, relational)**:
```
Database: mydb (SQL Server)
Schema captured: 2026-05-07 14:32:01 UTC

TABLE: Orders
  OrderId       int            NOT NULL  PK
  CustomerId    int            NOT NULL  FK → Customers.CustomerId
  OrderDate     datetime2      NOT NULL
  TotalAmount   decimal(18,2)  NOT NULL
  Status        nvarchar(20)   NOT NULL
  INDEX: IX_Orders_CustomerId (CustomerId)
  INDEX: IX_Orders_OrderDate (OrderDate)
```

---

## `aiyara db query`

Generate a query from natural language OR execute a raw statement.

```
aiyara db query <name> "<question-or-statement>"
    [--execute]
    [--page-size <n>]
    [--no-execute]
    [--json]
```

**Options**:
- `--execute` — Request execution of the generated or provided statement. Triggers
  the consent prompt.
- `--no-execute` — Suppress all execution for this invocation (overrides `--execute`).
  Useful for scripting where safety is critical.
- `--page-size` — Rows per page (default 20, max 500).

**Behaviour**:
1. If input is natural language: generate a query using the schema + Ollama assistant.
2. If `--execute` is set: display consent prompt with the exact statement before execution.
3. Write operations trigger the enhanced confirmation step (explicit phrase required).
4. In non-interactive mode (`Console.IsInputRedirected`): consent is denied automatically
   unless `--execute` is combined with `--yes` (read-only queries only).

**Consent prompt (read, interactive)**:
```
─────────────────────────────────────────────
 QUERY EXECUTION REQUEST
 Connection : mydb (SQL Server)
 Operation  : READ
 Statement  :
   SELECT TOP 20 OrderId, CustomerId, OrderDate, TotalAmount
   FROM Orders
   WHERE OrderDate >= DATEADD(day, -30, GETDATE())
   ORDER BY OrderDate DESC
─────────────────────────────────────────────
 Allow execution? [y/N]:
```

**Consent prompt (write, interactive)**:
```
─────────────────────────────────────────────
 ⚠  WRITE OPERATION — DATA WILL BE MODIFIED
 Connection : mydb (SQL Server)
 Operation  : WRITE
 Statement  :
   DELETE FROM Orders WHERE Status = 'Cancelled'
─────────────────────────────────────────────
 Type "execute" to confirm, or press Enter to cancel:
```

---

## `aiyara db cache invalidate`

Clear the in-memory schema cache for a specific connection or all connections.

```
aiyara db cache invalidate [<name>] [--all] [--json]
```

- `<name>` — Invalidate cache for one connection.
- `--all` — Invalidate cache for all connections.
