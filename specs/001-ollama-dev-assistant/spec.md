# Feature Specification: Aiyara — Ollama Senior Developer Assistant CLI Tool

**Feature Branch**: `001-ollama-dev-assistant`
**Created**: 2026-05-07
**Status**: Draft
**Input**: User description: "พัฒนาด้วย .NET และเรียกใช้งานผ่าน CLI โดยจะเรียกใช้งานเป็น dotnet tool โดยจะมีความสามารถในการพัฒนาโปรแกรมในประเภทต่างๆ รวมทั้งออกแบบฐานข้อมูลด้วย Code First พร้อมทั้งมีการทำ Unit Test, โดยการทำงานจะเป็นแบบ TDD เป็นหลัก และจะต้องมี Code Coverage ขั้นต่ำ คือ 90%"

## User Scenarios & Testing *(mandatory)*

### User Story 1 — Code Generation Assistance (Priority: P1)

A developer needs help writing production-quality code for a new program. They describe
what they want to build in plain language, and the assistant responds with clean, complete
code accompanied by explanations and trade-off analysis — as a senior developer colleague
would provide.

**Why this priority**: This is the core value proposition of the tool. Without general code
generation, no other capability has context.

**Independent Test**: A developer can invoke the tool with a plain-language description of
a task (e.g., "create a REST API endpoint that returns a list of products") and receive
complete, runnable code with explanation — without any other feature being present.

**Acceptance Scenarios**:

1. **Given** a developer describes a coding task in natural language,
   **When** they invoke the tool,
   **Then** the assistant returns complete, runnable code with an explanation of design decisions
   and any trade-offs made.

2. **Given** the developer's request is ambiguous,
   **When** the assistant detects multiple valid interpretations,
   **Then** it selects the most common interpretation, states its assumption, and delivers the
   result — rather than asking for clarification mid-session.

3. **Given** the assistant identifies a risk or anti-pattern in the developer's stated approach,
   **When** generating the response,
   **Then** it proactively flags the concern and suggests a better alternative alongside the
   requested implementation.

---

### User Story 2 — Code First Database Design (Priority: P2)

A developer needs to design a relational database schema from a business domain description.
The assistant generates entity definitions and migration instructions following a Code First
approach, allowing the schema to be derived from code rather than designed in a database tool.

**Why this priority**: Database design is a distinct, high-value task that requires domain
modelling expertise — a natural fit for a senior developer assistant persona.

**Independent Test**: A developer describes a business domain (e.g., "an e-commerce order
management system with products, orders, and customers") and receives entity definitions,
relationships, and migration instructions — independently of the code generation story.

**Acceptance Scenarios**:

1. **Given** a developer describes a business domain,
   **When** they request a database design,
   **Then** the assistant returns entity definitions with properties, relationships (one-to-many,
   many-to-many), and constraints clearly identified.

2. **Given** entity definitions have been produced,
   **When** the developer requests migration instructions,
   **Then** the assistant generates the migration steps needed to create the schema from the
   entity definitions, including index and constraint recommendations.

3. **Given** a developer asks for a specific relationship pattern (e.g., soft-delete, audit trail),
   **When** the assistant generates the design,
   **Then** the pattern is correctly applied to all relevant entities.

---

### User Story 3 — TDD Unit Test Generation (Priority: P3)

A developer wants to build a feature following Test-Driven Development. They describe a
unit of behaviour they need, and the assistant first produces a failing test that captures
the requirement, then produces the minimum implementation to make it pass.

**Why this priority**: TDD support is a distinguishing capability that elevates the tool
beyond simple code generation and enforces the Red-Green-Refactor discipline.

**Independent Test**: A developer describes a behaviour (e.g., "a function that calculates
VAT-inclusive price from a base price and rate") and receives a failing test first, then the
implementation — without any other feature being active.

**Acceptance Scenarios**:

1. **Given** a developer describes a unit of behaviour,
   **When** they request TDD assistance,
   **Then** the assistant first returns one or more test cases that would fail against an empty
   implementation, with clear assertions covering normal paths, edge cases, and error paths.

2. **Given** failing tests have been produced,
   **When** the developer requests the implementation,
   **Then** the assistant returns the minimum code required to make those tests pass — without
   over-engineering beyond the test's requirements.

3. **Given** an existing implementation is provided,
   **When** the developer requests test coverage analysis,
   **Then** the assistant identifies untested paths and produces additional tests targeting
   the 90% coverage threshold.

---

### User Story 4 — Code Review & Quality Feedback (Priority: P4)

A developer submits existing code and requests a senior-level review. The assistant
evaluates it for correctness, maintainability, and test coverage, then returns actionable
feedback prioritised by severity.

**Why this priority**: Closes the loop between code generation and quality assurance,
giving the tool a review capability that complements its generation capabilities.

**Independent Test**: A developer pastes code into the tool with a "review" request and
receives structured feedback covering at minimum: correctness issues, test coverage gaps,
and any design improvements — without generation or database features being needed.

**Acceptance Scenarios**:

1. **Given** a developer submits code for review,
   **When** the assistant analyses it,
   **Then** it returns feedback structured by severity (critical / warning / suggestion),
   each with a clear explanation and a recommended fix.

2. **Given** the submitted code has test coverage below 90%,
   **When** the assistant completes the review,
   **Then** it explicitly flags the coverage gap and lists the specific untested paths.

3. **Given** the submitted code contains an anti-pattern,
   **When** the assistant detects it,
   **Then** it names the anti-pattern, explains the risk, and provides a refactored alternative.

---

### Edge Cases

- What happens when the Ollama service is unavailable or returns an error?
- How does the tool behave when the developer's input exceeds the model's context limit?
- What if the developer requests code in a language or framework the configured model
  does not have knowledge of?
- How are conflicting instructions handled (e.g., "write this without error handling" for
  a function where error handling is safety-critical)?

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The tool MUST accept a natural-language task description from the developer
  and return a code response accompanied by rationale.
- **FR-002**: The tool MUST support a Code First database design mode that produces entity
  definitions and migration instructions from a domain description.
- **FR-003**: The tool MUST support a TDD mode that produces failing tests before the
  implementation when generating code.
- **FR-004**: The tool MUST support a code review mode that accepts existing code and returns
  structured feedback with severity levels.
- **FR-005**: The tool MUST flag risks and anti-patterns proactively in any response where
  they are detected, even if not explicitly requested.
- **FR-006**: The tool MUST be configurable for the Ollama base URL and target model name
  without modifying installed files.
- **FR-007**: The tool MUST target 90% code coverage for its own test suite and enforce
  this gate in its CI workflow.
- **FR-008**: The tool MUST support both human-readable and machine-readable (JSON) output
  formats selectable at invocation time.

### Key Entities

- **Conversation Turn**: A single request–response pair. Contains the developer's prompt,
  the assistant's response, and metadata (timestamp, model used, mode).
- **Code Artefact**: A named block of generated code within a response. Has a language,
  content, and optional filename suggestion.
- **Review Finding**: A single item of feedback from a code review. Has a severity
  (critical / warning / suggestion), a location reference, a description, and an
  optional recommended fix.
- **Database Entity**: A named domain object produced during Code First design. Has
  properties, relationships, and constraints.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A developer can go from a plain-language task description to runnable code
  within a single tool invocation, without needing to reformulate the request.
- **SC-002**: The tool's own test suite maintains a minimum of 90% line and branch coverage
  at every point in its version history.
- **SC-003**: Code review feedback is structured such that a developer can act on each
  finding independently, without requiring follow-up questions.
- **SC-004**: A developer can complete a full TDD cycle (failing test → implementation) in
  two consecutive invocations of the tool.
- **SC-005**: The tool produces a database entity design from a domain description that a
  developer can use directly as a starting point without significant rework.
- **SC-006**: 90% or more of generated code examples compile and pass a basic correctness
  check on the first attempt without manual correction.

## Assumptions

- Ollama is installed and running on the developer's local machine or an accessible host;
  the tool does not manage the Ollama lifecycle.
- The developer is the primary user — non-technical stakeholders are out of scope for v1.
- Conversation history is not persisted between separate tool invocations in v1;
  each invocation is stateless.
- The tool targets .NET developers as the primary audience; code examples default to C#
  unless the developer specifies another language.
- The configured Ollama model has sufficient capability for the requested task; the tool
  does not validate model capability before sending a request.
- Multi-turn interactive chat mode is out of scope for v1; single-invocation
  request-response is the primary interaction pattern.
