# Quickstart: Multi-Database Integration

**Feature**: 004-multi-db-integration | **Date**: 2026-05-07

This guide verifies the feature end-to-end. Complete all steps in order using a local
SQL Server and MongoDB instance (Docker Compose or local installs).

---

## Prerequisites

- Aiyara tool installed (`dotnet tool install --global Aiyara` or local equivalent)
- SQL Server accessible at `localhost,1433` with a database named `AiyaraDemo`
- MongoDB accessible at `localhost:27017` with a database named `AiyaraDemo`
- Ollama running with at least one model available

---

## Step 1 — Register a relational database connection

```bash
aiyara db register demo-sql \
  --type sqlserver \
  --connection-string "Server=localhost,1433;Database=AiyaraDemo;User Id=sa;Password=YourPass;"
```

**Expected**: `✓ Connection "demo-sql" registered (SQL Server — localhost:1433)`

---

## Step 2 — List registered connections

```bash
aiyara db list
```

**Expected**: `demo-sql` appears with status `✓ online`.

---

## Step 3 — Inspect the schema

```bash
aiyara db describe demo-sql
```

**Expected**: All tables in `AiyaraDemo` are listed with their columns, types, and
relationships. No credentials appear in output.

---

## Step 4 — Generate a schema-aware query

```bash
aiyara db query demo-sql "show me all orders placed in the last 7 days"
```

**Expected**: The assistant returns a T-SQL `SELECT` statement using the real table and
column names from `AiyaraDemo`. No prompt is shown (execution not requested).

---

## Step 5 — Execute a query with consent (read)

```bash
aiyara db query demo-sql "show me all orders placed in the last 7 days" --execute
```

**Expected**: A consent prompt appears showing the exact query. Type `y` to approve.
Results are displayed in a paginated table. First 20 rows shown with total row count.

---

## Step 6 — Deny a write operation

```bash
aiyara db query demo-sql "delete all cancelled orders" --execute
```

**Expected**: A write-operation consent prompt appears with `⚠ WRITE OPERATION` warning
and requires typing `execute` to confirm. Press Enter to cancel.
**Verify**: No rows are deleted after cancellation.

---

## Step 7 — Register a MongoDB connection

```bash
aiyara db register demo-mongo \
  --type mongodb \
  --connection-string "mongodb://localhost:27017/AiyaraDemo"
```

**Expected**: `✓ Connection "demo-mongo" registered (MongoDB — localhost:27017)`

---

## Step 8 — Generate a MongoDB query

```bash
aiyara db query demo-mongo "find all users who registered in the last 30 days"
```

**Expected**: The assistant returns a valid MQL query using the actual collection and
field names from the `AiyaraDemo` MongoDB database — not SQL syntax.

---

## Step 9 — Disable a connection

```bash
aiyara db disable demo-mongo
aiyara db list
```

**Expected**: `demo-mongo` shows `no (disabled)`. Subsequent queries no longer use it.

---

## Step 10 — Remove a connection

```bash
aiyara db remove demo-sql
aiyara db list
```

**Expected**: Confirmation prompt (type `y`). `demo-sql` no longer appears in the list.
Cached schema for `demo-sql` is gone.

---

## Validation Summary

| Step | What it validates |
|------|------------------|
| 1–2 | Connection registration and listing (FR-001, FR-002, FR-003, FR-005) |
| 3 | Schema introspection (FR-006) |
| 4 | Schema-aware query generation (FR-006, FR-008) |
| 5 | Read consent gate (FR-010) + paginated results (FR-012) |
| 6 | Write consent gate with stronger confirmation (FR-010, FR-011) |
| 7–8 | Multi-database type support, MQL generation (FR-014, FR-015) |
| 9 | Enable/disable without deletion (FR-012 Extension Management) |
| 10 | Connection removal + cache cleanup (FR-004) |
