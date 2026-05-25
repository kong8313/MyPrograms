---
description: General Windsurf assistant rules for any C#/.NET solution
trigger: always_on
---

## Techincal requirements
- Use .NET 8.0
- Follow SOLID principles
- Use dependency injection
- Implement asynchronous programming where applicable.
- Do pass cancellation tokens where applicable, all methods returning Task should accept CancellationToken.
- Write unit tests for business logic and use xUnit.
- Do not remove using statements from files, unless ask explicitly.
- Before applying any changes, follow usages of the code, check implementations and contracts.
- Do not use nullable reference types.
  - Value-type nullability (e.g., `int?`) is allowed when needed.
  - Prefer explicit null checks over reference-type nullability.

## Coding style
- Create abstraction only when it emerge from real usage patterns and actual needs for extensibility or variation.
- If necessary, private methods can return tuples, public methods should always return a named type.
- Do not create interfaces with single method, instead use delegates.
- For new files use file-scoped namespaces.
- Break down complex logic into smaller, testable methods.
- Never hardcode values just to satisfy tests.
- Prefer clear, self-explanatory code; add comments only when necessary for understanding.
- Avoid temporary debug output in source (e.g., Console.WriteLine, Debug.WriteLine).
- Follow repository analyzers and conventions (.editorconfig, etc.).

## Testing scope
- Prefer unit tests for pure/domain logic.
- Avoid mocking when possible; use integration tests when many external boundaries are involved.
- Include tests for error paths and boundary conditions, not only happy paths.