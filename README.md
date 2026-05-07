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

## Usage

```bash
# Database connection management
aiyara db register mydb --type sqlserver --connection-string "Server=...;Database=...;"
aiyara db list
aiyara db describe mydb
aiyara db disable mydb
aiyara db remove mydb --yes

# Schema-aware query generation
aiyara db query mydb "show me all orders placed in the last 7 days"

# Execute with explicit consent prompt
aiyara db query mydb "recent orders" --execute

# Pre-authorise all reads for this invocation (no per-query prompt)
aiyara db query mydb "recent orders" --execute --yes

# Machine-readable output
aiyara db list --json
```

## Configuration

| Method | Precedence | Example |
|--------|-----------|---------|
| CLI flag | Highest | `--connection-string "..."` |
| Environment variable | Lower | `AIYARA_DB_CONNECTION_STRING=...` |
| Saved default | Lowest | `aiyara db register ... (stored)` |

Ollama endpoint and model are configured via `AIYARA_OLLAMA_URL` and `AIYARA_OLLAMA_MODEL`.

## Safety

All database writes require typing `execute` at the confirmation prompt. Read queries require `y`. In non-interactive environments (piped input, CI) all execution is denied by default.

Credentials are stored AES-256-GCM encrypted at `~/.aiyara/connections.enc` and never appear in any output or log.

## Supported databases

| Type | Database |
|------|---------|
| Relational | SQL Server, PostgreSQL, SQLite |
| Document | MongoDB |
| Graph | Neo4j |

## Development

```bash
# Build
dotnet build

# Unit tests (no live DB needed)
dotnet test --filter "Category!=Integration"

# SQLite integration tests (embedded, no Docker)
dotnet test tests/Aiyara.Database.Tests --filter "FullyQualifiedName~Sqlite"

# All integration tests (requires Docker or live instances)
# Set AIYARA_TEST_SQLSERVER, AIYARA_TEST_POSTGRES, AIYARA_TEST_MONGODB, AIYARA_TEST_NEO4J
dotnet test tests/Aiyara.Database.Tests --filter "Category=Integration"
```

See [CLAUDE.md](CLAUDE.md) for architecture decisions, coding conventions, and TDD rules.

## Features in progress

| # | Feature | Status |
|---|---------|--------|
| 001 | Core Ollama assistant (code gen, TDD, code review) | Planned |
| 002 | Model selection + consent-gated web search | Planned |
| 003 | MCP server integration + vector knowledge base | Planned |
| 004 | Multi-database integration | In progress — US1 complete, US2–US4 pending Docker |
