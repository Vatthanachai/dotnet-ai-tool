# Feature Specification: Extensibility via MCP & Vector Knowledge Base

**Feature Branch**: `003-mcp-vector-db-extension`
**Created**: 2026-05-07
**Status**: Draft
**Input**: User description: "เพิ่ม feature สามารถเพิ่ม MCP หรือ Vector database เพื่อเพิ่มความสามารถได้"

## User Scenarios & Testing *(mandatory)*

### User Story 1 — MCP Server Registration & Tool Use (Priority: P1)

A developer wants to extend the assistant with capabilities provided by external services
— for example, a tool that can read files, call an API, or interact with a database.
Rather than building these capabilities into the assistant itself, the developer registers
an external server that implements a standard protocol, and the assistant automatically
discovers and uses the tools that server exposes when they are relevant to a request.

**Why this priority**: MCP is a protocol-level extensibility mechanism. It allows
open-ended capability growth without changing the core tool. It is placed at P1 because it
is the more general capability and establishes the plugin architecture the vector DB story
can also leverage.

**Independent Test**: A developer can register an external MCP server, ask the assistant
a question that requires a tool from that server, observe the assistant invoking the tool,
and receive an answer that incorporates the tool's output — without the vector DB feature
being present.

**Acceptance Scenarios**:

1. **Given** a developer has an MCP-compatible server running at a known address,
   **When** they register it with the tool,
   **Then** the tool confirms registration and lists the tools and resources that server
   advertises.

2. **Given** one or more MCP servers are registered,
   **When** the developer invokes the assistant with a request,
   **Then** the assistant evaluates whether any registered MCP tool is relevant to the
   request and, if so, invokes it automatically as part of answering.

3. **Given** the developer asks the assistant to list all registered extensions,
   **When** the tool displays them,
   **Then** each MCP server is listed with its address, connection status (reachable /
   unreachable), and the names of the tools it exposes.

4. **Given** a registered MCP server becomes unreachable during a session,
   **When** the assistant attempts to invoke one of its tools,
   **Then** the tool reports the connectivity failure, continues answering using available
   knowledge, and does not crash or produce a partial response.

5. **Given** a developer no longer wants a registered MCP server,
   **When** they remove it,
   **Then** the server and all its tools are immediately unavailable for future invocations
   and are removed from the registered list.

---

### User Story 2 — Vector Knowledge Base Indexing (Priority: P2)

A developer wants the assistant to have deep, accurate knowledge of their own codebase
or documentation — not just general programming knowledge. They index a directory of
files into a local knowledge base. Once indexed, the assistant can retrieve relevant
context from those files when answering project-specific questions, making responses
more accurate and grounded in the actual codebase.

**Why this priority**: Builds on US1's extension architecture. Provides the highest
practical value for developers working on large or unfamiliar codebases, but requires
US1's plugin infrastructure to be sound first.

**Independent Test**: A developer can index a local directory, ask a question about
its contents, and receive an answer that accurately references information from those
files — without MCP being configured at all.

**Acceptance Scenarios**:

1. **Given** a developer points the tool at a directory,
   **When** they request indexing,
   **Then** the tool processes the files, stores them in a local knowledge base, and
   reports the number of files indexed and any files that were skipped (e.g., unsupported
   format, too large).

2. **Given** a knowledge base has been indexed,
   **When** the developer asks a question related to the indexed content,
   **Then** the assistant retrieves the most relevant excerpts from the knowledge base
   and incorporates them into the response, citing the source file and location for
   each excerpt used.

3. **Given** the indexed codebase has changed since last indexing,
   **When** the developer requests a re-index,
   **Then** only the changed files are re-processed (incremental update), and the
   knowledge base reflects the current state of the directory.

4. **Given** a developer wants to remove a knowledge base,
   **When** they delete it by name,
   **Then** all associated stored data is removed and the knowledge base no longer
   influences future responses.

5. **Given** a developer asks a question that has no relevant content in the knowledge
   base,
   **When** the assistant searches it,
   **Then** the assistant answers using general knowledge and explicitly notes that
   nothing relevant was found in the knowledge base — it does not fabricate
   project-specific details.

---

### User Story 3 — Extension Management (Priority: P3)

A developer wants to manage all registered extensions — MCP servers and knowledge bases
— from a single interface. They can see what is registered, check health, enable or
disable individual extensions without removing them, and understand at a glance what
context and tools the assistant is working with in any given session.

**Why this priority**: Operational visibility becomes important once multiple extensions
exist. Required for confident daily use but not for initial functionality.

**Independent Test**: A developer with both an MCP server and a knowledge base registered
can list all extensions, disable one, verify it is no longer used in a response, then
re-enable it — without adding any new extensions.

**Acceptance Scenarios**:

1. **Given** multiple extensions (MCP servers and/or knowledge bases) are registered,
   **When** the developer lists all extensions,
   **Then** the output shows each extension's name, type (MCP / knowledge base), status
   (enabled / disabled / unreachable), and a brief description.

2. **Given** a developer disables an extension,
   **When** the assistant answers subsequent requests,
   **Then** the disabled extension's tools and knowledge are not used, as if it were
   not registered — without deleting the registration.

3. **Given** a developer re-enables a previously disabled extension,
   **When** the assistant answers the next request,
   **Then** the extension's tools and knowledge are available again.

---

### Edge Cases

- What happens when two registered MCP servers expose tools with identical names?
- What if a knowledge base index becomes corrupted or the storage location is moved?
- What if indexing a directory takes a long time — is there a progress indicator or
  timeout?
- What if the same file exists in two different knowledge bases — does the assistant
  deduplicate retrieved excerpts?
- What if an MCP tool invocation produces an error or unexpected output — how is that
  surfaced to the developer?
- What is the maximum size of a directory that can be indexed, and what happens when
  that limit is exceeded?

## Requirements *(mandatory)*

### Functional Requirements

**MCP Extension**

- **FR-001**: The tool MUST allow a developer to register an external MCP-compatible
  server by providing its address and an optional display name.
- **FR-002**: Upon registration, the tool MUST connect to the MCP server and retrieve the
  list of tools and resources it exposes.
- **FR-003**: During an assistant session, the tool MUST automatically consider registered
  and enabled MCP tools when formulating a response, invoking them when relevant.
- **FR-004**: The tool MUST surface MCP tool invocation failures as informational messages
  without aborting the overall response.
- **FR-005**: The tool MUST allow a developer to remove a registered MCP server by name.

**Vector Knowledge Base**

- **FR-006**: The tool MUST allow a developer to create a named knowledge base by
  indexing a local directory.
- **FR-007**: The tool MUST support incremental re-indexing so that only changed or
  new files are reprocessed on subsequent index operations.
- **FR-008**: When the assistant generates a response, it MUST search all enabled knowledge
  bases for relevant context and incorporate retrieved excerpts with source attribution
  (file path and approximate location).
- **FR-009**: When a knowledge base search returns no relevant content, the assistant MUST
  NOT fabricate project-specific information and MUST indicate that no relevant knowledge
  base content was found.
- **FR-010**: The tool MUST allow a developer to delete a named knowledge base and all
  its associated stored data.

**Extension Management (shared)**

- **FR-011**: The tool MUST provide a single command to list all registered extensions
  (MCP servers and knowledge bases) with their type, status, and key metadata.
- **FR-012**: The tool MUST allow individual extensions to be enabled or disabled without
  deleting their registration.
- **FR-013**: Disabled extensions MUST NOT contribute tools or knowledge to any assistant
  response.
- **FR-014**: When two MCP servers expose tools with conflicting names, the tool MUST
  disambiguate by prefixing the tool name with the server's display name, and MUST warn
  the developer of the conflict at registration time.

### Key Entities

- **MCP Server Registration**: A record of a registered external MCP server. Has a
  display name, address, enabled status, connection status, and a list of advertised
  tools/resources.
- **MCP Tool**: A capability advertised by a registered MCP server. Has a name,
  description, input schema, and the server it belongs to.
- **Knowledge Base**: A named collection of indexed content from a local directory.
  Has a name, source directory path, enabled status, index timestamp, and file count.
- **Knowledge Excerpt**: A chunk of content retrieved from a knowledge base in response
  to a query. Has a source file path, approximate location, and relevance score.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A developer can register an MCP server and use one of its tools in a
  response within two commands — registration and a question — with no additional
  configuration.
- **SC-002**: An assistant response that uses an MCP tool or knowledge base excerpt
  contains attribution for every externally sourced piece of information, allowing the
  developer to verify the source in one step.
- **SC-003**: Incremental re-indexing of a knowledge base processes only changed files;
  an unchanged directory produces zero file reprocessing operations.
- **SC-004**: An unreachable MCP server causes zero response failures — the assistant
  degrades gracefully and completes the response using available context.
- **SC-005**: A developer can disable an extension and confirm within the same session
  that subsequent responses no longer include content or tool results from it.
- **SC-006**: The tool correctly identifies and warns about tool name conflicts between
  two MCP servers at registration time, in 100% of cases where a conflict exists.

## Assumptions

- MCP server connectivity is assumed to follow a published standard protocol; the tool
  acts as an MCP client, not a server.
- The vector knowledge base storage is local to the developer's machine; cloud-hosted
  or shared vector stores are out of scope for v1.
- File types supported for indexing default to plain text and common source code
  formats; binary files (images, compiled artefacts) are skipped with a warning.
- The tool does not manage the lifecycle of MCP servers (starting, stopping); servers
  must already be running before registration.
- Extension registrations (MCP servers and knowledge bases) are stored at user level,
  not per-repository, consistent with the model preference from Feature 002.
- The number of MCP servers and knowledge bases a developer can register is not
  artificially limited in v1, but practical limits are determined by available system
  resources.
- Consent for MCP tool invocations follows the same pattern established in Feature 002
  for web search: the developer is informed when an external tool is about to be called,
  with an option to deny. [NEEDS CLARIFICATION: Should MCP tool invocations require
  per-call consent, or is consent granted once at server registration time?]
