# EF Docs Generator

A .NET 10 tool that generates documentation from Entity Framework Core models, including Mermaid ER diagrams and per-entity markdown documentation.

## Requirements

- .NET 10 SDK or later
- Target assembly must be built for .NET 10

Build the target project before running the tool. Dependencies are resolved from
the target build output, its `.deps.json` file, and the global NuGet package cache.

## Features

- **Mermaid ER Diagrams** - Generates entity-relationship diagrams in Mermaid format, viewable on GitHub, GitLab, and other markdown renderers
- **Per-Entity Documentation** - Creates individual markdown files for each entity with columns, indexes, and relationships
- **Notes Preservation** - User-added notes in entity docs are preserved when regenerating
- **Multiple DbContext Support** - Auto-detects or lets you specify which DbContext to document
- **Flexible Instantiation** - Works with design-time factories, parameterless constructors, or DbContextOptions constructors
- **Dependency-Aware Loading** - Uses the target assembly's dependency graph, allowing compatible projects to use different dependency versions from the tool
- **Value Converter Support** - Renders converted properties using Mermaid-safe provider types
- **Configurable Output** - Options for table names vs entity names, audit column exclusion, and more

## Installation

### As a Global Tool

```bash
dotnet tool install -g EfModelDocs.Tool
```

### As a Local Tool

```bash
dotnet new tool-manifest # if you don't have one
dotnet tool install EfModelDocs.Tool
```

## Usage

```bash
# Generate docs from a compiled assembly
ef-docs -a ./bin/Debug/net10.0/MyApp.dll

# Specify a DbContext when multiple exist
ef-docs -a ./bin/Debug/net10.0/MyApp.dll -c MyDbContext

# Custom output locations
ef-docs -a ./bin/Debug/net10.0/MyApp.dll -o docs/schema.md -d docs/entities

# List available DbContext types
ef-docs -a ./bin/Debug/net10.0/MyApp.dll --list-contexts

# Generate only the ER diagram (no entity docs)
ef-docs -a ./bin/Debug/net10.0/MyApp.dll --no-entity-docs
```

## Command Line Options

| Option | Short | Description | Default |
|--------|-------|-------------|---------|
| `--assembly` | `-a` | Path to assembly containing DbContext (required) | |
| `--context` | `-c` | DbContext class name (auto-detected if only one) | |
| `--output` | `-o` | Output path for Mermaid ER diagram | `schema.md` |
| `--docs` | `-d` | Output directory for entity documentation | `docs/entities` |
| `--list-contexts` | `-l` | List all DbContext types and exit | |
| `--use-table-names` | | Use database table names in diagrams (default) | |
| `--use-entity-names` | | Use CLR entity class names instead | |
| `--exclude-audit` | | Exclude audit columns from output | |
| `--audit-columns` | | Comma-separated list of audit column names | See below |
| `--exclude-owned` | | Exclude owned type properties | |
| `--expand-many-to-many` | | Show junction tables for M:N relationships | |
| `--no-entity-docs` | | Skip generating individual entity docs | |
| `--exclude` | | Comma-separated list of entities to exclude | |

### Default Audit Columns

When using `--exclude-audit`, these columns are excluded by default:
- `CreatedAt`, `UpdatedAt`
- `CreatedBy`, `UpdatedBy`
- `DeletedAt`, `DeletedBy`
- `IsDeleted`

Override with `--audit-columns`:

```bash
ef-docs -a ./bin/Debug/net10.0/MyApp.dll --exclude-audit --audit-columns "Created,Modified,Deleted"
```

## Output Examples

### ER Diagram

The generated `schema.md` contains a Mermaid diagram:

```mermaid
erDiagram
    products {
        uuid Id "PK"
        string Name
        uuid CategoryId "FK"
        datetime CreatedAt
    }
    categories {
        uuid Id "PK"
        string Name
    }
    categories ||--o{ products : "CategoryId"
```

### Entity Documentation

Each entity gets a markdown file (`docs/entities/products.md`):

```markdown
# products

**Schema:** `public`
**Table:** `products`
**Entity:** `Product`

## Primary Key

- `Id`

## Columns

| Column | Type | Nullable | Key | Default | Description |
|--------|------|----------|-----|---------|-------------|
| `Id` | `uuid` | No | PK | | |
| `Name` | `text` | No | | | |
| `CategoryId` | `uuid` | No | FK->categories | | |

## Relationships

- **products** (`CategoryId`) -> **categories** (`Id`)

## Notes

<!-- NOTES_START -->
<!-- Add your notes here. This section is preserved when regenerating. -->
<!-- NOTES_END -->
```

## DbContext Instantiation

The tool tries multiple strategies to create your DbContext:

1. **IDesignTimeDbContextFactory<T>** - If you have a design-time factory, it will be used
2. **Parameterless constructor** - If available
3. **DbContextOptions constructor** - Creates options with SQLite in-memory provider (just to build the model)

If your DbContext requires services from DI, implement `IDesignTimeDbContextFactory<T>`:

```csharp
public class MyDbContextFactory : IDesignTimeDbContextFactory<MyDbContext>
{
    public MyDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<MyDbContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;

        return new MyDbContext(options);
    }
}
```

## CI/CD Integration

Add documentation generation to your build pipeline:

```yaml
# GitHub Actions example
- name: Generate EF Documentation
  run: |
    dotnet tool restore
    dotnet build
    dotnet tool run ef-docs -a ./src/MyApp/bin/Debug/net10.0/MyApp.dll -o docs/schema.md -d docs/entities

- name: Commit documentation changes
  uses: stefanzweifel/git-auto-commit-action@v5
  with:
    commit_message: "docs: update EF schema documentation"
    file_pattern: "docs/**/*.md"
```

## Release Process

Releases are managed by [Release Please](https://github.com/googleapis/release-please). Changes merged into `main` update an open release pull request based on Conventional Commit messages:

- `fix:` produces a patch release.
- `feat:` produces a minor release.
- Breaking changes produce a minor release while the project is below `1.0.0`.

Other changes accumulate in the release pull request without publishing immediately. Merging the release pull request updates the package version and changelog, creates the version tag and GitHub Release, and triggers the NuGet publishing workflow.

The release workflow requires a fine-grained personal access token stored as the `RELEASE_PLEASE_TOKEN` Actions secret. Restrict the token to this repository and grant read/write access to contents, pull requests, and issues. NuGet publishing continues to use the `nuget` environment and trusted publishing.

## Building from Source

```bash
git clone https://github.com/Sean-Stilwell/ef-docs-generator.git
cd ef-docs-generator
dotnet build
dotnet pack -c Release -o ./artifacts

# Install locally for testing
dotnet tool install --global --add-source ./artifacts EfModelDocs.Tool
```

## License

MIT License - see [LICENSE](LICENSE) for details.
