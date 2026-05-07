# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

<!-- SPECKIT START -->
For additional context about technologies to be used, project structure,
shell commands, and other important information, read the current plan:
specs/004-multi-db-integration/plan.md
<!-- SPECKIT END -->

## Project Overview

**Aiyara** — a .NET 10 project (solution: `Aiyara.slnx`). The `src/` and `tests/` directories are scaffolded but empty; structure grows as features are added via the Speckit workflow.

## Commands

```powershell
# Build
dotnet build

# Run all tests
dotnet test

# Run a single test project
dotnet test tests/<ProjectName>

# Run tests with filter
dotnet test --filter "FullyQualifiedName~MyTest"

# Add a new project to the solution
dotnet new classlib -o src/<Name> && dotnet sln add src/<Name>
dotnet new xunit -o tests/<Name> && dotnet sln add tests/<Name>
```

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
