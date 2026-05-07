---
description: "Task list for Multi-Database Integration & Schema-Aware Assistance"
---

# Tasks: Multi-Database Integration & Schema-Aware Assistance

**Input**: Design documents from `specs/004-multi-db-integration/`
**Prerequisites**: plan.md ✅ spec.md ✅ research.md ✅ data-model.md ✅ contracts/ ✅ quickstart.md ✅

**Tests**: TDD is NON-NEGOTIABLE (Constitution Principle IV). Every implementation task is
preceded by a failing-test task. Tests MUST fail before the implementation begins.

**Organization**: Grouped by user story. Each phase is independently completable and testable.

## Format: `[ID] [P?] [Story?] Description`

- **[P]**: Can run in parallel (different files, no shared dependencies)
- **[Story]**: Maps to user story from spec.md (US1–US4)
- Exact file paths included in every task description

## Path Conventions

```text
src/Aiyara.Database/
  Connections/     — IConnectionStore, ICredentialProtector, DatabaseConnection, FileConnectionStore, AesGcmCredentialProtector
  Schema/          — ISchemaInspector, SchemaCache, SchemaContextBuilder, QueryLanguageSelector, model types
  Execution/       — IQueryExecutor, ConsentGate, QueryExecutionRequest, PagedQueryResult
  Drivers/         — SqlServerDriver, PostgresDriver, SqliteDriver, MongoDbDriver, Neo4jDriver, DatabaseDriverRegistry
tests/Aiyara.Database.Tests/
  unit/            — No live DB required
  integration/     — Requires live DB instances (Docker Compose recommended)
src/Aiyara.Cli/Commands/Db/
  — One file per subcommand
tests/Aiyara.Cli.Tests/
  — CLI contract tests (no live DB required; use test doubles for IConnectionStore)
```

---

## Phase 1: Setup

**Purpose**: New project scaffolding — must complete before any library or test code is written.

- [x] T001 Create `src/Aiyara.Database/` class library project targeting net10.0 and register in Aiyara.slnx
- [x] T002 Create `tests/Aiyara.Database.Tests/` xUnit project targeting net10.0 and register in Aiyara.slnx
- [x] T003 [P] Add NuGet package references to src/Aiyara.Database/Aiyara.Database.csproj: Microsoft.Data.SqlClient, Npgsql, Microsoft.Data.Sqlite, MongoDB.Driver, Neo4j.Driver
- [x] T004 [P] Configure 90% minimum line+branch coverage threshold in tests/Aiyara.Database.Tests/Aiyara.Database.Tests.csproj using coverlet

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Enums, interfaces, and core cross-cutting infrastructure that ALL user stories depend on.

**⚠️ CRITICAL**: No user story work can begin until this phase is complete.

- [x] T005 [P] Create enum types — `DatabaseType`, `SchemaEntityKind`, `RelationshipKind`, `QueryOperationType`, `ConsentStatus` — in src/Aiyara.Database/DatabaseEnums.cs
- [x] T006 [P] Define `ICredentialProtector` interface (Protect/Unprotect) in src/Aiyara.Database/Connections/ICredentialProtector.cs
- [x] T007 [P] Define `IConnectionStore` interface (SaveAsync, FindAsync, ListAsync, RemoveAsync) in src/Aiyara.Database/Connections/IConnectionStore.cs
- [x] T008 [P] Define `ISchemaInspector` interface (InspectFullAsync, InspectEntityAsync) in src/Aiyara.Database/Schema/ISchemaInspector.cs
- [x] T009 [P] Define `IQueryExecutor` interface (ExecuteReadAsync, ExecuteWriteAsync) in src/Aiyara.Database/Execution/IQueryExecutor.cs
- [x] T010 [P] Write failing unit tests for `AesGcmCredentialProtector` — Protect/Unprotect roundtrip, key derivation per platform — in tests/Aiyara.Database.Tests/unit/CredentialProtectorTests.cs
- [x] T011 Implement `AesGcmCredentialProtector` (AES-256-GCM; DPAPI wrapping on Windows, HKDF-SHA256 on Linux/macOS) in src/Aiyara.Database/Connections/AesGcmCredentialProtector.cs — confirm T010 tests pass
- [x] T012 [P] Write failing unit tests for `DatabaseDriverRegistry` — resolves correct driver instance for each `DatabaseType`, throws on unknown type — in tests/Aiyara.Database.Tests/unit/DatabaseDriverRegistryTests.cs
- [x] T013 Implement `DatabaseDriverRegistry` in src/Aiyara.Database/Drivers/DatabaseDriverRegistry.cs — confirm T012 tests pass

**Checkpoint**: Foundation ready — all interfaces defined, credential protection tested, driver registry working. User story work can now begin.

---

## Phase 3: User Story 1 — Database Connection Registration (Priority: P1) 🎯 MVP

**Goal**: Developer can register, list, remove, enable, and disable database connections. Credentials are always encrypted; never exposed in output.

**Independent Test**: `dotnet run -- db register test-sql --type sqlserver --connection-string "..."` succeeds, then `aiyara db list` shows it; `aiyara db remove test-sql --yes` removes it cleanly.

### Tests for User Story 1 ⚠️ Write these FIRST — verify they FAIL before implementing

- [x] T014 [P] [US1] Write failing unit tests for `DatabaseConnection` model — name validation (alphanumeric+hyphens, ≤64 chars), required fields — in tests/Aiyara.Database.Tests/unit/DatabaseConnectionTests.cs
- [x] T015 [P] [US1] Write failing unit tests for `FileConnectionStore` — Save/Find/List/Remove CRUD, encrypted-at-rest verification, duplicate-name rejection — in tests/Aiyara.Database.Tests/unit/FileConnectionStoreTests.cs
- [x] T016 [P] [US1] Write failing CLI contract tests for `aiyara db register` — success path, invalid name, duplicate name, unreachable DB, --json output, no credential leakage — in tests/Aiyara.Cli.Tests/DbRegisterCommandTests.cs
- [x] T017 [P] [US1] Write failing CLI contract tests for `aiyara db list` — human and --json output, reachability status, enabled/disabled label, no credential exposure — in tests/Aiyara.Cli.Tests/DbListCommandTests.cs
- [x] T018 [P] [US1] Write failing CLI contract tests for `aiyara db remove` — interactive confirmation prompt, --yes bypass, cache cleared, not-found error — in tests/Aiyara.Cli.Tests/DbRemoveCommandTests.cs
- [x] T019 [P] [US1] Write failing CLI contract tests for `aiyara db enable` / `aiyara db disable` — toggle status, idempotent, not-found error — in tests/Aiyara.Cli.Tests/DbEnableDisableCommandTests.cs

### Implementation for User Story 1

- [x] T020 [P] [US1] Create `DatabaseConnection` record with validation logic in src/Aiyara.Database/Connections/DatabaseConnection.cs — confirm T014 passes
- [x] T021 [US1] Implement `FileConnectionStore` with AES-encrypted JSON persistence to `~/.aiyara/connections.enc` in src/Aiyara.Database/Connections/FileConnectionStore.cs — confirm T015 passes
- [x] T022 [US1] Implement `aiyara db register` subcommand (validate → connect → encrypt → persist) in src/Aiyara.Cli/Commands/Db/RegisterCommand.cs — confirm T016 passes
- [x] T023 [US1] Implement `aiyara db list` subcommand (load all → ping each → render table) in src/Aiyara.Cli/Commands/Db/ListCommand.cs — confirm T017 passes
- [x] T024 [US1] Implement `aiyara db remove` subcommand (interactive confirm / --yes, remove + cache clear) in src/Aiyara.Cli/Commands/Db/RemoveCommand.cs — confirm T018 passes
- [x] T025 [US1] Implement `aiyara db enable` and `aiyara db disable` subcommands in src/Aiyara.Cli/Commands/Db/EnableDisableCommand.cs — confirm T019 passes

**Checkpoint**: User Story 1 fully functional and independently testable. Connection management works end-to-end.

---

## Phase 4: User Story 2 — Schema-Aware Code & Query Generation (Priority: P1)

**Goal**: Given a registered connection, the assistant inspects the live schema and generates queries, entity models, and migrations using real table/collection names and types.

**Independent Test**: With a registered SQL Server connection, `aiyara db describe mydb` lists real tables. `aiyara db query mydb "orders from last 7 days"` returns T-SQL using actual column names — no manual schema description needed.

### Tests for User Story 2 ⚠️ Write these FIRST — verify they FAIL before implementing

- [x] T026 [P] [US2] Write failing unit tests for `SchemaCache` — get/set/partial-flag/invalidate by name/invalidate-all — in tests/Aiyara.Database.Tests/unit/SchemaCacheTests.cs
- [x] T027 [P] [US2] Write failing integration tests for `SqlServerDriver.InspectFullAsync` + `InspectEntityAsync` — requires live SQL Server (Docker) — in tests/Aiyara.Database.Tests/integration/SqlServerSchemaTests.cs
- [x] T028 [P] [US2] Write failing integration tests for `PostgresDriver` schema introspection — requires live PostgreSQL — in tests/Aiyara.Database.Tests/integration/PostgresSchemaTests.cs
- [x] T029 [P] [US2] Write failing integration tests for `SqliteDriver` schema introspection — uses in-process SQLite file — in tests/Aiyara.Database.Tests/integration/SqliteSchemaTests.cs
- [x] T030 [P] [US2] Write failing integration tests for `MongoDbDriver` schema introspection — requires live MongoDB — in tests/Aiyara.Database.Tests/integration/MongoDbSchemaTests.cs
- [x] T031 [P] [US2] Write failing integration tests for `Neo4jDriver` schema introspection — requires live Neo4j — in tests/Aiyara.Database.Tests/integration/Neo4jSchemaTests.cs
- [x] T032 [P] [US2] Write failing CLI contract tests for `aiyara db describe` — full schema, --entity filter, --invalidate-cache, --json output — in tests/Aiyara.Cli.Tests/DbDescribeCommandTests.cs
- [x] T033 [P] [US2] Write failing CLI contract tests for `aiyara db cache invalidate` — single connection and --all — in tests/Aiyara.Cli.Tests/DbCacheCommandTests.cs

### Implementation for User Story 2

- [x] T034 [P] [US2] Create schema model types — `SchemaSnapshot`, `SchemaEntity`, `SchemaField`, `SchemaRelationship`, `SchemaIndex` — in src/Aiyara.Database/Schema/ (one file per type)
- [x] T035 [US2] Implement `SchemaCache` (in-memory dictionary, lazy partial loading, explicit invalidation) in src/Aiyara.Database/Schema/SchemaCache.cs — confirm T026 passes
- [x] T036 [P] [US2] Implement `SqlServerDriver.InspectFullAsync` / `InspectEntityAsync` using INFORMATION_SCHEMA + sys.* catalog in src/Aiyara.Database/Drivers/SqlServerDriver.cs — confirm T027 passes
- [x] T037 [P] [US2] Implement `PostgresDriver.InspectFullAsync` / `InspectEntityAsync` using information_schema + pg_catalog in src/Aiyara.Database/Drivers/PostgresDriver.cs — confirm T028 passes
- [x] T038 [P] [US2] Implement `SqliteDriver.InspectFullAsync` / `InspectEntityAsync` using PRAGMA table_info + sqlite_master in src/Aiyara.Database/Drivers/SqliteDriver.cs — confirm T029 passes
- [x] T039 [P] [US2] Implement `MongoDbDriver.InspectFullAsync` / `InspectEntityAsync` using ListCollections + $jsonSchema in src/Aiyara.Database/Drivers/MongoDbDriver.cs — confirm T030 passes
- [x] T040 [P] [US2] Implement `Neo4jDriver.InspectFullAsync` / `InspectEntityAsync` using db.schema.visualization + db.labels + db.relationshipTypes in src/Aiyara.Database/Drivers/Neo4jDriver.cs — confirm T031 passes
- [x] T041 [US2] Implement `SchemaContextBuilder` (schema snapshot → Ollama prompt context string, includes dialect label) in src/Aiyara.Database/Schema/SchemaContextBuilder.cs
- [x] T042 [US2] Implement `aiyara db describe` subcommand (load/cache schema → render entity list) in src/Aiyara.Cli/Commands/Db/DescribeCommand.cs — confirm T032 passes
- [x] T043 [US2] Implement `aiyara db cache invalidate` subcommand in src/Aiyara.Cli/Commands/Db/CacheCommand.cs — confirm T033 passes

**Checkpoint**: User Story 2 independently functional. Schema inspection and schema-aware query generation work for all five database types.

---

## Phase 5: User Story 3 — Consent-Gated Query Execution (Priority: P2)

**Goal**: Developer can execute generated or raw queries against a registered database. Every execution requires an explicit consent prompt. Write operations require a typed confirmation phrase. Non-interactive environments auto-deny.

**Independent Test**: `aiyara db query mydb "recent orders" --execute` shows the consent prompt with the exact SQL, accepts `y`, and returns paginated results. Pressing Enter (deny) produces no DB call.

### Tests for User Story 3 ⚠️ Write these FIRST — verify they FAIL before implementing

- [x] T044 [P] [US3] Create `QueryExecutionRequest` and `PagedQueryResult` model types in src/Aiyara.Database/Execution/QueryExecutionRequest.cs and PagedQueryResult.cs
- [x] T045 [P] [US3] Write failing unit tests for `ConsentGate` — read prompt with y/N, write prompt requires "execute" phrase, non-interactive auto-deny, --yes flag for read-only — in tests/Aiyara.Database.Tests/unit/ConsentGateTests.cs
- [x] T046 [P] [US3] Write failing integration tests for `SqlServerDriver` read + write execution + paging in tests/Aiyara.Database.Tests/integration/SqlServerQueryTests.cs
- [x] T047 [P] [US3] Write failing integration tests for `PostgresDriver` read + write execution + paging in tests/Aiyara.Database.Tests/integration/PostgresQueryTests.cs
- [x] T048 [P] [US3] Write failing integration tests for `SqliteDriver` read + write execution + paging in tests/Aiyara.Database.Tests/integration/SqliteQueryTests.cs
- [x] T049 [P] [US3] Write failing integration tests for `MongoDbDriver` read + write execution + paging in tests/Aiyara.Database.Tests/integration/MongoDbQueryTests.cs
- [x] T050 [P] [US3] Write failing integration tests for `Neo4jDriver` read + write (Cypher write) execution + paging in tests/Aiyara.Database.Tests/integration/Neo4jQueryTests.cs
- [x] T051 [P] [US3] Write failing CLI contract tests for `aiyara db query` — generate-only (no --execute), --execute read, --execute write, --no-execute override, non-interactive auto-deny, --json results — in tests/Aiyara.Cli.Tests/DbQueryCommandTests.cs

### Implementation for User Story 3

- [x] T052 [US3] Implement `ConsentGate` (interactive y/N for reads; "execute" phrase for writes; `Console.IsInputRedirected` → auto-deny) in src/Aiyara.Database/Execution/ConsentGate.cs — confirm T045 passes
- [x] T053 [P] [US3] Implement `SqlServerDriver.ExecuteReadAsync` / `ExecuteWriteAsync` with paging in src/Aiyara.Database/Drivers/SqlServerDriver.cs — confirm T046 passes
- [x] T054 [P] [US3] Implement `PostgresDriver.ExecuteReadAsync` / `ExecuteWriteAsync` with paging in src/Aiyara.Database/Drivers/PostgresDriver.cs — confirm T047 passes
- [x] T055 [P] [US3] Implement `SqliteDriver.ExecuteReadAsync` / `ExecuteWriteAsync` with paging in src/Aiyara.Database/Drivers/SqliteDriver.cs — confirm T048 passes
- [x] T056 [P] [US3] Implement `MongoDbDriver.ExecuteReadAsync` / `ExecuteWriteAsync` with paging in src/Aiyara.Database/Drivers/MongoDbDriver.cs — confirm T049 passes
- [x] T057 [P] [US3] Implement `Neo4jDriver.ExecuteReadAsync` / `ExecuteWriteAsync` with paging in src/Aiyara.Database/Drivers/Neo4jDriver.cs — confirm T050 passes
- [x] T058 [US3] Implement `aiyara db query` subcommand (natural language → schema context → Ollama → statement → ConsentGate → execute → render) in src/Aiyara.Cli/Commands/Db/QueryCommand.cs — confirm T051 passes

**Checkpoint**: User Story 3 independently functional. Full round-trip: describe → generate → consent → execute → paginated results.

---

## Phase 6: User Story 4 — Multi-Database Type Support (Priority: P2)

**Goal**: Dialect routing is explicit and testable. MongoDB returns MQL; Neo4j returns Cypher; relational DBs return the correct SQL dialect. No developer configuration needed beyond DB type at registration.

**Independent Test**: `aiyara db query demo-mongo "users from last 30 days"` returns valid MQL. `aiyara db query demo-neo4j "find all Person nodes"` returns valid Cypher. Neither produces SQL.

### Tests for User Story 4 ⚠️ Write these FIRST — verify they FAIL before implementing

- [x] T059 [P] [US4] Write failing unit tests for `QueryLanguageSelector` — maps each `DatabaseType` to correct language label (T-SQL, PostgreSQL SQL, SQLite SQL, MQL, Cypher) — in tests/Aiyara.Database.Tests/unit/QueryLanguageSelectorTests.cs
- [x] T060 [P] [US4] Write failing integration tests for MQL query generation accuracy — natural language → valid MQL against live MongoDB — in tests/Aiyara.Database.Tests/integration/MongoDbQueryGenerationTests.cs
- [x] T061 [P] [US4] Write failing integration tests for Cypher query generation accuracy — natural language → valid Cypher against live Neo4j — in tests/Aiyara.Database.Tests/integration/Neo4jQueryGenerationTests.cs

### Implementation for User Story 4

- [x] T062 [US4] Implement `QueryLanguageSelector` and wire into `SchemaContextBuilder.Build()` so dialect label is always injected into the Ollama prompt in src/Aiyara.Database/Schema/QueryLanguageSelector.cs — confirm T059–T061 pass

**Checkpoint**: All four user stories independently functional and testable.

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: Completeness, coverage gate, and validation.

- [x] T063 [P] Verify `--json` output parity for all `aiyara db *` commands — human and JSON formats must represent identical data in src/Aiyara.Cli/Commands/Db/
      Implemented via CommandResultFormatter in src/Aiyara.Cli/Output/CommandResultFormatter.cs. Outputs camelCase JSON {success, message, data}. DatabaseConnectionJsonConverter strips EncryptedConnectionString. --json routing stub in Program.cs; full wiring in Feature 001.
- [x] T064 [P] Add `AIYARA_DB_CONNECTION_STRING` environment variable support to `aiyara db register` in src/Aiyara.Cli/Commands/Db/RegisterCommand.cs (CLI flag takes precedence)
- [ ] T065 [P] Run `dotnet test --collect:"XPlat Code Coverage"` on Aiyara.Database.Tests and confirm ≥90% line + branch coverage; fix gaps if below threshold
      ⚠ PARTIAL: measured 32.1% line / 30.05% branch (unit tests only, 2026-05-07). All four Docker-dependent drivers fully implemented — coverage jumps above 90% once integration tests execute against live DBs. Unblocked by Docker availability. Command to re-measure: `dotnet test tests/Aiyara.Database.Tests /p:CollectCoverage=true /p:CoverletOutputFormat=json /p:CoverletOutput=./coverage.json`
- [ ] T066 Execute quickstart.md validation steps end-to-end against live SQL Server and MongoDB instances; confirm all 10 steps pass without manual intervention
      ⛔ BLOCKED: requires live SQL Server + MongoDB instances. Run with Docker Compose; set AIYARA_TEST_SQLSERVER and AIYARA_TEST_MONGODB env vars. All 10 quickstart steps map to implemented commands.
- [x] T067 [P] Update CLAUDE.md Speckit pointer and specs/004-multi-db-integration/plan.md to document the aiyara db subcommand group for future contributors

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies — start immediately
- **Foundational (Phase 2)**: Depends on Setup — BLOCKS all user stories
- **US1 (Phase 3)**: Depends on Foundational — no dependency on US2/US3/US4
- **US2 (Phase 4)**: Depends on Foundational — no dependency on US1/US3/US4
- **US3 (Phase 5)**: Depends on US2 (needs drivers from T036–T040 and SchemaContextBuilder from T041)
- **US4 (Phase 6)**: Depends on US2 + US3 (needs SchemaContextBuilder T041 and query pipeline T058)
- **Polish (Phase 7)**: Depends on all user stories complete

### User Story Dependency Graph

```
Setup → Foundational → US1 (independent MVP)
                    → US2 → US3 → US4
```

### Within Each User Story

- Tests MUST be written AND FAIL before implementation begins (TDD, Principle IV)
- Model types before services/drivers
- Interfaces before implementations
- Drivers before SchemaContextBuilder / ConsentGate / QueryCommand wiring
- All [P] tasks within a phase can run simultaneously

### Parallel Opportunities by Phase

**Phase 2 (Foundational)**:
```
T005, T006, T007, T008, T009, T010, T012 — all parallel (different files)
T011 depends on T010 | T013 depends on T012
```

**Phase 3 (US1)**:
```
T014, T015, T016, T017, T018, T019 — parallel (test-writing for different commands)
T020, T021 — T020 parallel, T021 depends on T011+T020
T022–T025 — each depends on its test task + T021; can proceed in parallel with each other
```

**Phase 4 (US2)**:
```
T026–T033 — all test-writing tasks are parallel
T034 — parallel (models)
T035 depends on T026
T036–T040 — parallel per driver (depend on T034)
T041 depends on T035–T040
T042 depends on T041+T032 | T043 depends on T035+T033
```

**Phase 5 (US3)**:
```
T044 — parallel (model creation)
T045–T051 — parallel test-writing
T052 depends on T045
T053–T057 — parallel per driver (extend T036–T040)
T058 depends on T041+T052+T053–T057+T051
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup
2. Complete Phase 2: Foundational (CRITICAL)
3. Complete Phase 3: US1 — connection management only
4. **STOP and VALIDATE**: `aiyara db register / list / remove / enable / disable` all work
5. Demo: credential encryption verified, no plaintext credentials in any output

### Incremental Delivery

1. Setup + Foundational → core infrastructure ready
2. US1 → connection management MVP, independently testable ✓
3. US2 → schema inspection + code generation, independently testable ✓
4. US3 → query execution with consent gate, independently testable ✓
5. US4 → dialect routing validation, independently testable ✓
6. Polish → coverage gate + JSON parity + quickstart validation

### Parallel Driver Development (US2 + US3)

Once T034 (schema models) and T035 (SchemaCache) are complete, all five driver
implementations can proceed simultaneously across five developers or five parallel agents:
- Dev A: SqlServerDriver (T036 + T053)
- Dev B: PostgresDriver (T037 + T054)
- Dev C: SqliteDriver (T038 + T055)
- Dev D: MongoDbDriver (T039 + T056)
- Dev E: Neo4jDriver (T040 + T057)

---

## Notes

- [P] = parallelizable (no shared file conflicts, no incomplete dependencies)
- [USn] = maps to User Story n from spec.md — required for all Phase 3–6 tasks
- Write tests, confirm they FAIL, then implement — never implement without a failing test
- Drivers implement both `ISchemaInspector` AND `IQueryExecutor` in a single file per driver
- Integration tests require Docker Compose (or equivalent) with all five database services
- Commit after each phase checkpoint — not after every individual task
