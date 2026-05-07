# Implementation Plan: Multi-Database Integration & Schema-Aware Assistance

**Branch**: `004-multi-db-integration` | **Date**: 2026-05-07 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `specs/004-multi-db-integration/spec.md`

## Summary

Adds direct database connectivity to Aiyara so the assistant can inspect live schemas,
generate schema-accurate queries and entity models, and execute statements with explicit
developer consent. Supports five database types across three paradigms: relational
(SQL Server, PostgreSQL, SQLite), document (MongoDB), and graph (Neo4j). All functionality
lives in a new `Aiyara.Database` library; the CLI gains a new `db` subcommand group.

**MTP assumption**: The original feature description referenced "MTP". After analysis this
was treated as extraneous (Option C — database-only scope, no MCP/MTP transport layer).
This assumption must be confirmed before tasks are generated.

## Technical Context

**Language/Version**: C# / .NET 10
**Primary Dependencies**:
- `Microsoft.Data.SqlClient` — SQL Server schema introspection + query execution
- `Npgsql` — PostgreSQL driver
- `Microsoft.Data.Sqlite` — SQLite driver
- `MongoDB.Driver` — MongoDB schema introspection + MQL execution
- `Neo4j.Driver` — Neo4j Bolt protocol + Cypher execution
- Credential encryption: `System.Security.Cryptography.AesGcm` (cross-platform); DPAPI
  wrapper on Windows via `ProtectedData`
**Storage**: User-profile directory (`~/.aiyara/connections.enc`) — AES-256-GCM encrypted
JSON file for registered connections; in-memory `Dictionary<string, SchemaSnapshot>` for
session-scoped schema cache
**Testing**: xUnit + `dotnet test`; integration tests require live database instances
(local Docker or CI service containers); minimum 90% line + branch coverage
**Target Platform**: Cross-platform .NET 10 tool (Windows, Linux, macOS)
**Project Type**: Library (`Aiyara.Database`) + thin CLI extension (`Aiyara.Cli` db subcommands)
**Performance Goals**: Schema cache must serve responses ≥5× faster than live introspection
for schemas with >50 tables; query result paging default 20 rows per page
**Constraints**: No cross-database queries; no DB server lifecycle management; credentials
never in plaintext in any output path; non-interactive mode always defaults to deny execution
**Scale/Scope**: Single-developer local tool; targets developer's locally accessible databases

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principle | Status | Notes |
|-----------|--------|-------|
| I. Senior Developer Persona | ✅ PASS | Schema-aware output, proactive safety warnings on writes, dialect-correct query generation all reflect senior-level judgment. System prompt layer unchanged. |
| II. Library-First Architecture | ✅ PASS | All database logic in `Aiyara.Database` library. CLI layer only adds subcommand wiring. One-way dependency: `Aiyara.Cli` → `Aiyara.Database`. |
| III. .NET Tool CLI Interface | ✅ PASS | New `aiyara db *` subcommands follow existing CLI patterns. `--json` flag supported on all new commands. Credentials accepted via flag or env var. |
| IV. Test-First Development | ✅ PASS | TDD required; integration tests must hit real DB instances. Schema introspection, consent gate, and credential encryption all need contract tests written first. |
| V. Simplicity & YAGNI | ⚠️ JUSTIFIED | Five database drivers in one library increases dependency surface. Justified because the feature requirement explicitly names five database types. All five share a common interface — no driver-specific abstraction layers added. Single `Aiyara.Database` project, not one per driver. |

**Post-Phase 1 re-check**: Pass. Three total library projects (`Aiyara.Core`,
`Aiyara.Database`, `Aiyara.Cli`) — within the spirit of Principle II. No fourth project added.

## Project Structure

### Documentation (this feature)

```text
specs/004-multi-db-integration/
├── plan.md              # This file
├── research.md          # Phase 0 output
├── data-model.md        # Phase 1 output
├── quickstart.md        # Phase 1 output
├── contracts/           # Phase 1 output
└── tasks.md             # Phase 2 output (/speckit-tasks — NOT created here)
```

### Source Code (repository root)

```text
src/
├── Aiyara.Core/               # Existing: Ollama client, persona, prompt engine
├── Aiyara.Database/           # NEW: all database functionality
│   ├── Connections/           # Connection registration, storage, credential encryption
│   ├── Schema/                # Schema introspection + in-memory cache
│   ├── Execution/             # Consent-gated query execution + result paging
│   └── Drivers/               # One adapter per DB type (SqlServer, Postgres, Sqlite,
│                              #   MongoDb, Neo4j) all implementing shared interfaces
└── Aiyara.Cli/                # Existing: dotnet tool entry point; adds db subcommands

tests/
├── Aiyara.Core.Tests/         # Existing
├── Aiyara.Database.Tests/
│   ├── unit/                  # Credential encryption, schema cache, consent gate logic
│   └── integration/           # Real DB instances required (SQL Server, Postgres,
│                              #   Sqlite, MongoDB, Neo4j via Docker)
└── Aiyara.Cli.Tests/          # Existing; add db subcommand CLI contract tests
```

**Structure Decision**: Single-project library (`Aiyara.Database`) containing all five
driver adapters and shared infrastructure. Avoids the per-driver project explosion while
keeping the CLI layer clean. All driver-specific NuGet packages are referenced by
`Aiyara.Database` only.

## Complexity Tracking

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| Five external NuGet driver packages in one library | Feature requirement names SQL Server, PostgreSQL, SQLite, MongoDB, Neo4j explicitly | Cannot serve all five DB types without their respective drivers; consolidation into one library avoids a fourth project |

---

## Phase 0: Research

*Findings that resolved NEEDS CLARIFICATION items and informed design decisions.*

### research.md

See [`research.md`](research.md) — generated below.

---

## Phase 1: Design Artefacts

See [`data-model.md`](data-model.md), [`contracts/`](contracts/), [`quickstart.md`](quickstart.md).
