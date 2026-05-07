# Feature Specification: Multi-Database Integration & Schema-Aware Assistance

**Feature Branch**: `004-multi-db-integration`
**Created**: 2026-05-07
**Status**: Draft — 1 clarification pending (see Assumptions)
**Input**: User description: "เพิ่ม feature รองรับการใช้งาน MTP และการเรียกใช้ database ต่างๆ เช่น SQL Server, SQLite, PostgreSQL, MongoDB หรือ Neo4j เป็นต้น"

## User Scenarios & Testing *(mandatory)*

### User Story 1 — Database Connection Registration (Priority: P1)

A developer registers one or more live database connections with the tool. Each connection
has a display name and stores the address and credentials needed to reach the database.
Once registered, the assistant can use that connection to understand the database's real
structure when helping with any database-related task in the session.

**Why this priority**: All other database capabilities depend on the tool knowing how to
reach a database. This is the foundational story.

**Independent Test**: A developer can register a database connection, ask the tool to
describe the database structure, and receive an accurate summary — without any
query-generation or code-generation capability being present.

**Acceptance Scenarios**:

1. **Given** a developer provides a named connection with an address and credentials,
   **When** they register it,
   **Then** the tool verifies it can reach the database, reports success, and stores
   the connection under the given name for future use.

2. **Given** a developer provides credentials that cannot connect to the target database,
   **When** registration is attempted,
   **Then** the tool reports the failure with a clear reason and does not store the
   invalid connection.

3. **Given** one or more connections are registered,
   **When** the developer lists connections,
   **Then** each connection is shown with its display name, database type, host, and
   current reachability status — without exposing stored credentials.

4. **Given** a developer removes a named connection,
   **When** the removal completes,
   **Then** the connection and any cached schema data are deleted, and the connection
   no longer appears in the list or influences assistant responses.

---

### User Story 2 — Schema-Aware Code & Query Generation (Priority: P1)

A developer asks the assistant for help writing a query, generating entity models, or
producing migration scripts. When a registered database connection is active, the
assistant inspects the live schema to produce output that matches the actual tables,
collections, fields, types, and relationships — rather than making assumptions.

**Why this priority**: This is the core value of database integration. Without it, the
assistant cannot produce project-accurate output.

**Independent Test**: A developer with a registered relational database can ask "generate
a query that returns all orders placed in the last 30 days" and receive a query using the
actual table and column names from their schema, without manually describing the schema.

**Acceptance Scenarios**:

1. **Given** a developer has a registered connection and asks for a query,
   **When** the assistant generates it,
   **Then** the query uses the real table/collection names, field names, and data types
   from the live schema, and includes a brief explanation of what the query does.

2. **Given** a developer asks the assistant to generate entity models for their database,
   **When** the assistant inspects the schema,
   **Then** it produces entity definitions matching every table/collection in the schema,
   including relationships and key constraints.

3. **Given** a developer asks for a migration to add a field or change a constraint,
   **When** the assistant generates the migration,
   **Then** the migration is correct for the target database type and based on the current
   live schema — not a generic template.

4. **Given** the developer's question references a table or collection that does not exist
   in the schema,
   **When** the assistant detects the mismatch,
   **Then** it flags the discrepancy, lists the actual available entities, and asks the
   developer to confirm before generating any output.

---

### User Story 3 — Consent-Gated Query Execution (Priority: P2)

A developer asks the assistant to run a query directly against a registered database —
for example to verify that a generated query returns the expected results, or to inspect
sample data. Before executing any statement, the tool displays the exact query to be run
and requires explicit approval. Write operations (INSERT, UPDATE, DELETE, DROP, and their
equivalents for non-relational databases) require a separate, stronger confirmation.

**Why this priority**: Read-only inspection has clear value. Write operations carry risk.
Both require consent, but the consent bar for writes is higher. Placed at P2 because
schema-aware generation (US2) delivers value without execution.

**Independent Test**: A developer can ask the assistant to run a SELECT query, observe the
consent prompt showing the exact query, approve it, and see the results inline — without
the code generation story being exercised.

**Acceptance Scenarios**:

1. **Given** the assistant is about to execute a read-only query,
   **When** it presents the consent prompt,
   **Then** the prompt shows the exact query text, the target connection name, and a
   yes/no question before any database contact occurs.

2. **Given** the assistant is about to execute a write operation,
   **When** it presents the consent prompt,
   **Then** the prompt explicitly warns that the operation will modify data, shows the
   exact statement, and requires the developer to type a confirmation phrase — not just
   press yes.

3. **Given** the developer denies query execution,
   **When** the tool continues,
   **Then** no query is sent to the database and the assistant explains what the query
   would have done, using schema knowledge only.

4. **Given** a query executes successfully,
   **When** results are returned,
   **Then** the assistant presents them in a readable format and, for large result sets,
   shows only the first page with a note on total row count.

---

### User Story 4 — Multi-Database Type Support (Priority: P2)

The tool correctly handles the structural differences between relational databases
(SQL Server, PostgreSQL, SQLite), document databases (MongoDB), and graph databases
(Neo4j). Schema inspection, query generation, and execution use the correct
terminology and query language for each type — SQL for relational, MQL for document,
Cypher for graph — without the developer having to specify which syntax to use.

**Why this priority**: Without this, the tool cannot serve developers working on
non-relational systems. Required for the feature to fulfil its stated scope.

**Independent Test**: A developer with a MongoDB connection registered can ask the
assistant to "find all users who signed up in the last week" and receive a correct MQL
query using their actual collection and field names — without any SQL being generated.

**Acceptance Scenarios**:

1. **Given** a registered connection is to a relational database,
   **When** the developer requests a query,
   **Then** the assistant generates valid SQL in the dialect appropriate for that database
   type (T-SQL for SQL Server, standard SQL for PostgreSQL/SQLite).

2. **Given** a registered connection is to a document database (MongoDB),
   **When** the developer requests a query,
   **Then** the assistant generates a valid query in the document query language,
   reflecting the collection and document structure from the live schema.

3. **Given** a registered connection is to a graph database (Neo4j),
   **When** the developer requests a traversal or pattern match,
   **Then** the assistant generates a valid Cypher query using the actual node labels and
   relationship types from the live graph schema.

4. **Given** a developer asks for entity model generation from a graph database,
   **When** the assistant inspects the schema,
   **Then** it produces node and relationship entity definitions appropriate for a
   Code First graph mapping, not a relational table structure.

---

### Edge Cases

- What if a registered connection becomes unreachable mid-session while the assistant
  is generating schema-dependent output?
- What if two registered databases have tables/collections with identical names — how
  does the assistant distinguish them in a response?
- What if a schema is extremely large (thousands of tables) — does the assistant inspect
  the full schema or only the portions relevant to the current question?
- What if stored credentials expire or are rotated after registration?
- What if a query execution produces an error from the database — how is this shown?
- What if the developer asks for a cross-database query involving two different registered
  connections?

## Requirements *(mandatory)*

### Functional Requirements

**Connection Management**

- **FR-001**: The tool MUST allow a developer to register a named database connection
  by providing a display name, database type, and connection details.
- **FR-002**: Upon registration, the tool MUST verify connectivity and report success or
  failure with a clear reason before storing the connection.
- **FR-003**: Stored credentials MUST NOT be displayed in plain text in any listing,
  log output, or error message.
- **FR-004**: The tool MUST allow a developer to remove a named connection and all its
  associated cached schema data.
- **FR-005**: The tool MUST report the reachability status of each registered connection
  when listing connections.

**Schema Inspection & Code Generation**

- **FR-006**: When a registered connection is in scope, the tool MUST inspect the live
  schema before generating queries, entity models, or migrations — not rely on
  the developer to describe the schema manually.
- **FR-007**: Schema inspection results MUST be cached for the duration of a session to
  avoid repeated round-trips; the developer MUST be able to invalidate the cache
  explicitly.
- **FR-008**: The tool MUST generate queries, entity models, and migrations using the
  correct query language and conventions for the target database type.
- **FR-009**: When generated output references a schema element that does not exist,
  the tool MUST flag this explicitly and list available alternatives.

**Query Execution**

- **FR-010**: The tool MUST NOT execute any query without first displaying the exact
  statement and receiving explicit developer approval.
- **FR-011**: Write operations MUST require a stronger confirmation step than read
  operations; the developer MUST be required to acknowledge the destructive nature
  of the operation.
- **FR-012**: Query results MUST be paginated; the tool MUST NOT return unbounded
  result sets to the terminal.
- **FR-013**: The tool MUST support a flag to disable all query execution for an
  invocation, restricting the tool to schema inspection and code generation only.

**Database Type Support**

- **FR-014**: The tool MUST support connections to: SQL Server, PostgreSQL, SQLite
  (relational); MongoDB (document); Neo4j (graph).
- **FR-015**: The tool MUST use the correct query language for each database type
  without requiring the developer to specify it.

### Key Entities

- **Database Connection**: A registered connection to a live database. Has a display
  name, database type, connection details (credentials stored securely), reachability
  status, and last-verified timestamp.
- **Schema Snapshot**: A cached representation of a database's structure at a point
  in time. Contains tables/collections/node types, fields/properties, relationships,
  indexes, and constraints.
- **Query Execution Request**: A request to run a statement against a registered
  connection. Has the statement text, target connection, operation type (read / write),
  consent status, and result.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A developer can register a database, ask a schema-specific question, and
  receive accurate output based on the live schema — all within one session, without
  manually describing any table or field names.
- **SC-002**: 100% of query executions are preceded by a consent prompt showing the
  exact statement; zero queries reach the database without explicit developer approval.
- **SC-003**: Write-operation consent prompts are visually and behaviourally distinct
  from read-operation prompts, such that a developer cannot accidentally approve a
  destructive statement.
- **SC-004**: The tool generates syntactically valid queries for all five supported
  database types in 100% of test cases where the schema is available.
- **SC-005**: Stored connection credentials are never exposed in any output, log, or
  error message — verified by inspection of all output paths.
- **SC-006**: Schema inspection results served from cache produce a response at least
  5× faster than a full live inspection, for schemas above a minimum threshold size.

## Assumptions

- Connection credentials are stored in an encrypted user-level store; per-repository
  credential storage is out of scope for v1.
- The tool connects to databases as a read/query client; it does not manage database
  server lifecycle (start, stop, provision).
- Cross-database queries (joining data from two different registered connections) are
  out of scope for v1.
- Schema inspection covers structure only (tables, fields, types, relationships,
  indexes); row-level data is never inspected without an explicit query execution request
  with developer consent.
- For graph databases, "schema" means the set of node labels, relationship types, and
  their properties as reported by the database's introspection capabilities.
- [NEEDS CLARIFICATION: The feature description references "MTP" — it is unclear
  whether this means MCP (Model Context Protocol, covered in Feature 003) used as a
  transport layer for database access, or a distinct protocol/capability. How database
  connections are exposed or accessed via MTP/MCP, if at all, needs confirmation before
  planning.]
