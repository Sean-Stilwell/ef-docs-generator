# Repository Guidelines

## Project Structure & Module Organization

The solution is a .NET 10 command-line tool. Production code lives in `src/EfDocsGenerator/`: `Program.cs` coordinates execution, `CliOptions.cs` parses and validates arguments, `DbContextLoader.cs` loads target assemblies and creates EF Core contexts, and `MermaidGenerator.cs` writes diagrams and entity documentation. Shared target-framework and package versions are defined in `Directory.Build.props` and `Directory.Packages.props`; update those files rather than duplicating versions in the project file. Build artifacts under `bin/` and `obj/` are generated and must not be committed.

Tests live in `tests/EfDocsGenerator.Tests/`; compiled loader fixtures live in `tests/EfDocsGenerator.TestModels/`. Keep both projects in `EfDocsGenerator.sln`.

## Build, Test, and Development Commands

- `dotnet restore EfDocsGenerator.sln` restores centrally managed NuGet packages.
- `dotnet build EfDocsGenerator.sln` compiles the tool in Debug mode.
- `dotnet run --project src/EfDocsGenerator -- --help` runs the CLI locally; arguments after `--` are passed to `ef-docs`.
- `dotnet test EfDocsGenerator.sln` runs all test projects.
- `dotnet test EfDocsGenerator.sln --coverage --coverage-output-format cobertura` runs tests and writes Cobertura coverage under `TestResults/`.
- `dotnet format EfDocsGenerator.sln --verify-no-changes` checks formatting before submission.
- `dotnet pack src/EfDocsGenerator/EfDocsGenerator.csproj -c Release` validates NuGet tool packaging.

## Coding Style & Naming Conventions

Use four-space indentation and standard modern C# conventions: file-scoped namespaces, nullable reference types, implicit usings, PascalCase for public members and types, camelCase for locals and parameters, and `_camelCase` for private fields. Keep one primary type per file and use descriptive names tied to the CLI or EF Core domain. Prefer small methods, early returns, and existing collection-expression syntax where it improves clarity. Run `dotnet format` after editing C#.

## Testing Guidelines

Use xUnit for new tests and name files after the subject, such as `CliOptionsTests.cs`. Name tests by behavior, for example `Parse_WithContextOption_SetsContextName`. Cover argument parsing, validation failures, relationship rendering, note preservation, and DbContext-loading strategies. Use temporary directories for generated documentation and avoid machine-specific paths.

## Commit & Pull Request Guidelines

Follow the established Conventional Commit style, such as `feat: add composite index output`, `fix: preserve entity notes`, or `chore(build): update EF Core`. Keep commits focused and imperative. Pull requests should explain the user-visible change, list validation commands, link relevant issues, and include a short before/after Mermaid or Markdown sample when generated output changes. Do not commit generated build output or unrelated formatting changes.
