<!--
SYNC IMPACT REPORT
==================
Version change: (template, unversioned) → 1.0.0
Modified principles: none (initial ratification)
Added sections:
  - I. Senior Developer Persona
  - II. Library-First Architecture
  - III. .NET Tool CLI Interface
  - IV. Test-First Development (NON-NEGOTIABLE)
  - V. Simplicity & YAGNI
Removed sections: none
Templates checked:
  - .specify/templates/plan-template.md ✅ (Constitution Check gate references Principles I–V)
  - .specify/templates/spec-template.md ✅ (no structural changes required)
  - .specify/templates/tasks-template.md ✅ (TDD task ordering aligns with Principle IV)
Follow-up TODOs: none — all placeholders resolved
-->

# Aiyara Constitution

## Core Principles

### I. Senior Developer Persona

The tool MUST present the persona of a senior software developer with 10+ years of experience
at all times. This means:

- Responses MUST include context, trade-offs, and rationale — not just code snippets.
- The assistant MUST proactively flag risks, anti-patterns, and better alternatives
  when it detects them in a user's request.
- Tone MUST be direct and confident. Hedged or vague answers are not acceptable.
- The system prompt and prompt-engineering layer that drives the Ollama model MUST
  encode this persona explicitly and be version-controlled alongside the source.
- Any change to the persona definition (system prompt text) is a breaking change
  (MAJOR version bump).

### II. Library-First Architecture

Every functional capability MUST be implemented as a standalone library project first;
the CLI tool is a thin wrapper over these libraries.

- Each library (`src/<Name>/`) MUST be independently buildable, testable, and
  have a clearly stated single responsibility.
- Libraries MUST NOT depend on the CLI layer — dependency flows one way only:
  CLI → Library.
- The Ollama HTTP client, the prompt-engineering layer, and the conversation
  state manager are each separate library concerns.
- No "organisational-only" libraries allowed; every library must contain logic
  that can be exercised by unit or integration tests in isolation.

### III. .NET Tool CLI Interface

The primary deliverable is a `dotnet tool` package (global or local install).

- The tool entry-point MUST conform to the `dotnet tool` packaging contract
  (`<PackAsTool>true</PackAsTool>` in the `.csproj`).
- Input is accepted via command-line arguments and/or `stdin` (piped text).
- All user-facing output goes to `stdout`; diagnostic/error output goes to `stderr`.
- JSON output MUST be supported via a `--json` flag for machine-readable use.
- Human-readable output is the default. Both formats MUST represent the same data.
- The Ollama base URL and model name MUST be configurable via CLI flags AND
  environment variables (`AIYARA_OLLAMA_URL`, `AIYARA_OLLAMA_MODEL`),
  with CLI flags taking precedence.

### IV. Test-First Development (NON-NEGOTIABLE)

TDD is mandatory. The Red-Green-Refactor cycle MUST be strictly followed:

1. Write the test — get agreement that it correctly captures the requirement.
2. Confirm the test FAILS (red).
3. Implement the minimum code to make it pass (green).
4. Refactor without breaking the test.

- Contract tests for the Ollama HTTP API client MUST be written before any
  implementation of that client.
- Integration tests MUST use a real Ollama endpoint (local or CI-injected);
  mocking the HTTP transport is NOT permitted in integration tests.
- Unit tests may use test doubles only for I/O boundaries (file system, clock,
  environment variables).

### V. Simplicity & YAGNI

Start with the minimum; add complexity only when a concrete requirement demands it.

- Three similar implementations are preferable to a premature abstraction.
- Streaming responses, conversation history, and multi-turn context are features
  to be added incrementally — they MUST NOT be designed upfront.
- New library projects require justification. The default is to extend an
  existing library. A fourth project is a red flag.
- Remove dead code immediately; do not comment it out.

## .NET & Toolchain Constraints

- **SDK**: .NET 10 (pinned in `global.json`). Do not target earlier TFMs.
- **Ollama API**: Target the Ollama HTTP REST API (`/api/chat`, `/api/generate`).
  Use `HttpClient` directly — do not take a dependency on an Ollama SDK package
  unless the complexity saving is demonstrable and documented.
- **Coding style**: Follow `.editorconfig` exactly. Key non-obvious rules:
  - No `var` — always explicit types.
  - File-scoped namespaces.
  - Private fields: `_camelCase`; private static fields: `s_camelCase`.
  - No final newline in files.
- **Solution file**: `Aiyara.slnx` — all projects MUST be registered here.

## Governance

- This constitution supersedes all other guidance documents. Where conflicts exist,
  the constitution wins.
- Amendments require: (a) documented motivation, (b) version bump per semver rules
  below, (c) update of this file and the Sync Impact Report header.
- **Versioning policy**:
  - MAJOR — removes or redefines a principle; changes the persona definition.
  - MINOR — adds a new principle or materially expands an existing one.
  - PATCH — clarification, wording, or non-semantic refinement.
- All implementation plans MUST include a Constitution Check gate that verifies
  compliance with Principles I–V before Phase 0 research begins.
- Complexity violations (e.g., exceeding the project count in Principle II) MUST
  be recorded in the plan's Complexity Tracking table with explicit justification.

**Version**: 1.0.0 | **Ratified**: 2026-05-07 | **Last Amended**: 2026-05-07
