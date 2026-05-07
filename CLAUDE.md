# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

<!-- SPECKIT START -->
For additional context about technologies to be used, project structure,
shell commands, and other important information, read the current plan:
specs/004-multi-db-integration/plan.md
<!-- SPECKIT END -->

## Project Overview

**Aiyara** — a .NET 10 `dotnet tool` that acts as a Senior Developer AI assistant powered by a local [Ollama](https://ollama.com) instance. Invoked via `aiyara` on the command line.

**Solution**: `Aiyara.slnx` | **SDK**: .NET 10 (pinned in `global.json`)

### Projects

| Project | Type | Purpose |
|---------|------|---------|
| `src/Aiyara.Database` | Class library | DB connectivity — connections, schema inspection, query execution, all 5 drivers |
| `src/Aiyara.Cli` | dotnet tool | CLI entry point; `aiyara db *` subcommands |
| `tests/Aiyara.Database.Tests` | xUnit | Unit + integration tests for the database library |
| `tests/Aiyara.Cli.Tests` | xUnit | CLI contract tests (no live DB needed) |

### Source layout

```
src/Aiyara.Database/
  Connections/   — IConnectionStore, ICredentialProtector, DatabaseConnection,
                   FileConnectionStore, AesGcmCredentialProtector
  Schema/        — ISchemaInspector, SchemaCache, SchemaContextBuilder,
                   QueryLanguageSelector, models (SchemaSnapshot, SchemaEntity,
                   SchemaField, SchemaRelationship, SchemaIndex)
  Execution/     — IQueryExecutor, ConsentGate, QueryExecutionRequest, PagedQueryResult
  Drivers/       — SqlServerDriver, PostgresDriver, SqliteDriver, MongoDbDriver,
                   Neo4jDriver, DatabaseDriverRegistry
src/Aiyara.Cli/
  Commands/Db/   — RegisterCommand, ListCommand, RemoveCommand, EnableDisableCommand,
                   DescribeCommand, CacheCommand, QueryCommand
  Output/        — CommandResultFormatter (JSON + human rendering, DatabaseConnectionJsonConverter)
```

## Commands

```powershell
# Build entire solution
dotnet build

# Run all unit tests (excludes Category=Integration)
dotnet test --filter "Category!=Integration"

# Run unit tests only for one project
dotnet test tests/Aiyara.Database.Tests --filter "Category!=Integration"

# Run SQLite integration tests (no Docker needed)
dotnet test tests/Aiyara.Database.Tests --filter "FullyQualifiedName~SqliteSchemaTests|FullyQualifiedName~SqliteQueryTests"

# Run integration tests that need live DBs (set env vars first)
$env:AIYARA_TEST_SQLSERVER = "Server=localhost,1433;Database=Test;..."
$env:AIYARA_TEST_POSTGRES  = "Host=localhost;Database=Test;..."
$env:AIYARA_TEST_MONGODB   = "mongodb://localhost:27017/Test"
$env:AIYARA_TEST_NEO4J     = "bolt://localhost:7687"
dotnet test tests/Aiyara.Database.Tests --filter "Category=Integration"

# Run a single test by name
dotnet test --filter "FullyQualifiedName~MyTestName"

# Run with coverage report
dotnet test tests/Aiyara.Database.Tests --collect:"XPlat Code Coverage"

# Add a new library project
dotnet new classlib -o src/<Name> --framework net10.0
dotnet sln Aiyara.slnx add src/<Name>/<Name>.csproj

# Add a new test project
dotnet new xunit -o tests/<Name>.Tests --framework net10.0
dotnet sln Aiyara.slnx add tests/<Name>.Tests/<Name>.Tests.csproj
dotnet add tests/<Name>.Tests reference src/<Name>
```

## Architecture decisions

- **Library-first**: all logic lives in `Aiyara.Database`; the CLI is a thin wrapper
- **Credential storage**: AES-256-GCM, HKDF-SHA256 key derivation, stored at `~/.aiyara/connections.enc`
- **Schema cache**: in-memory per session, explicit invalidation only — no TTL
- **Consent gate**: reads require `y`; writes require typing `execute`; `Console.IsInputRedirected` → always deny
- **Drivers**: each implements both `ISchemaInspector` and `IQueryExecutor` in a single file
- **Schema context**: `SchemaContextBuilder` converts a `SchemaSnapshot` into an Ollama prompt context string; `QueryLanguageSelector` injects the correct dialect label (T-SQL / PostgreSQL SQL / SQLite SQL / MQL / Cypher) per `DatabaseType`
- **Test doubles**: `InMemoryConnectionStore` in `Aiyara.Cli.Tests` — all CLI contract tests use it; no live DB needed for CLI tests
- **JSON output**: `CommandResultFormatter.FormatJson(result)` produces `{ "success": bool, "message": string, "data": any }` in camelCase. `DatabaseConnectionJsonConverter` strips `EncryptedConnectionString` from all JSON output. Wire with `CommandResultFormatter.WriteToConsole(result, args.Contains("--json"))` in each subcommand.
- **Coverage**: 90% gate enforced in `Aiyara.Database.Tests.csproj`. Unit-only coverage is ~32% — the four Docker-dependent drivers (SqlServer, Postgres, MongoDB, Neo4j) bring it above 90% when integration tests run. Current unit test count: **97**.

## C# Coding Conventions

These are enforced by `.editorconfig` — follow them exactly:

- **No `var`** — always use explicit types
- **File-scoped namespaces** — `namespace Foo;` not `namespace Foo { ... }`
- **Primary constructors preferred** where applicable
- **Expression-bodied properties/accessors** preferred; expression-bodied methods are not preferred
- **Private fields**: `_camelCase` prefix
- **Private static fields**: `s_camelCase` prefix
- **Interfaces**: `IPascalCase`
- **System usings first**, separated from other usings by a blank line
- **No final newline** at end of file
- Braces on their own line (Allman style)
- Pattern matching preferred over `is`/`as` casts

## TDD rules (Constitution Principle IV — non-negotiable)

1. Write the test first — confirm it fails
2. Implement minimum code to make it pass
3. Refactor without breaking tests

Integration tests must hit real database instances. Never mock the HTTP transport or database drivers in integration tests. Unit tests may use test doubles only for I/O boundaries.
