# Aiyara

A `dotnet tool` that acts as a **Senior Developer AI assistant** (10+ years experience persona) powered by a local [Ollama](https://ollama.com) instance. Helps with code generation, Code First database design, TDD unit test generation, and code review — entirely on-device.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Ollama](https://ollama.com) running locally (or on an accessible host)

## Install

```bash
# From source
dotnet pack src/Aiyara.Cli
dotnet tool install --global --add-source src/Aiyara.Cli/nupkg Aiyara
```

## Database commands (`aiyara db`)

### Connection management

```bash
# Register a connection (CLI flag or env var for the connection string)
aiyara db register mydb --type sqlserver --connection-string "Server=...;Database=...;"
aiyara db register mydb --type sqlserver    # uses AIYARA_DB_CONNECTION_STRING env var

# Supported types: sqlserver | postgres | sqlite | mongodb | neo4j

aiyara db list                    # list all connections with reachability status
aiyara db list --json             # machine-readable output
aiyara db enable  mydb            # enable a disabled connection
aiyara db disable mydb            # disable without removing
aiyara db remove  mydb            # interactive confirmation required
aiyara db remove  mydb --yes      # skip confirmation (non-interactive / scripts)
```

### Schema inspection

```bash
aiyara db describe mydb                      # show full schema (uses cache if warm)
aiyara db describe mydb --entity Orders      # describe one table/collection/node label
aiyara db describe mydb --invalidate-cache   # force fresh inspection from live DB
aiyara db describe mydb --json               # machine-readable output

aiyara db cache invalidate mydb              # clear cached schema for one connection
aiyara db cache invalidate --all             # clear cache for all connections
```

### Query generation & execution

```bash
# Generate a query from natural language (no execution)
aiyara db query mydb "show me all orders placed in the last 7 days"

# Generate and execute (triggers consent prompt)
aiyara db query mydb "recent orders" --execute

# Pre-authorise all reads for this invocation — no per-query prompt
aiyara db query mydb "recent orders" --execute --yes

# Suppress all execution (safe mode for scripts)
aiyara db query mydb "recent orders" --no-execute

# Machine-readable results
aiyara db query mydb "recent orders" --execute --json
```

## JSON output format

All `aiyara db` commands support `--json`. The response envelope is always:

```json
{
  "success": true,
  "message": "2 connection(s) found.",
  "data": [ ... ]
}
```

`data` is `null` for commands that don't return a payload (remove, enable, disable, cache). Connection objects in JSON output never include the encrypted credential bytes.

## Safety

| Action | Consent required |
|--------|-----------------|
| Generate query (no execution) | None |
| Execute read query | Type `y` at prompt |
| Execute write query | Type `execute` at prompt |
| Non-interactive / CI | All execution denied automatically |

Credentials are stored AES-256-GCM encrypted at `~/.aiyara/connections.enc` and never appear in any output or log.

## Configuration

| Variable | Purpose | Overridden by |
|----------|---------|---------------|
| `AIYARA_DB_CONNECTION_STRING` | Default connection string for `db register` | `--connection-string` flag |
| `AIYARA_OLLAMA_URL` | Ollama base URL | `--ollama-url` flag |
| `AIYARA_OLLAMA_MODEL` | Ollama model name | `--model` flag |

## Supported databases

| Paradigm | Database | Query language |
|----------|---------|---------------|
| Relational | SQL Server | T-SQL |
| Relational | PostgreSQL | PostgreSQL SQL |
| Relational | SQLite | SQLite SQL |
| Document | MongoDB | MQL |
| Graph | Neo4j | Cypher |

The correct query language is selected automatically from the registered database type — no manual configuration needed.

## Development

```bash
# Build
dotnet build

# Unit tests (no live DB needed) — 97 tests
dotnet test --filter "Category!=Integration"

# SQLite integration tests (embedded, no Docker) — 5 tests
dotnet test tests/Aiyara.Database.Tests --filter "FullyQualifiedName~Sqlite"

# All integration tests (requires Docker or live instances)
$env:AIYARA_TEST_SQLSERVER = "Server=localhost,1433;Database=Test;User Id=sa;Password=...;"
$env:AIYARA_TEST_POSTGRES  = "Host=localhost;Database=Test;Username=postgres;Password=...;"
$env:AIYARA_TEST_MONGODB   = "mongodb://localhost:27017/Test"
$env:AIYARA_TEST_NEO4J     = "bolt://neo4j:password@localhost:7687"
dotnet test tests/Aiyara.Database.Tests --filter "Category=Integration"

# Coverage report (90% gate — requires integration tests for full coverage)
dotnet test tests/Aiyara.Database.Tests /p:CollectCoverage=true /p:CoverletOutputFormat=json
```

See [CLAUDE.md](CLAUDE.md) for architecture decisions, coding conventions, and TDD rules.

## Roadmap

| # | Feature | Status |
|---|---------|--------|
| 001 | Core Ollama assistant — code gen, TDD, code review | Planned |
| 002 | Model selection + consent-gated web search | Planned |
| 003 | MCP server integration + vector knowledge base | Planned |
| 004 | Multi-database integration | **66 / 67 tasks complete** — pending Docker integration test run (T065–T066) |
