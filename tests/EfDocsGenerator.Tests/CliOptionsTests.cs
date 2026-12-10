using Xunit;

namespace EfDocsGenerator.Tests;

public sealed class CliOptionsTests
{
    [Fact]
    public void Parse_WithNoArguments_UsesDocumentedDefaults()
    {
        var options = CliOptions.Parse([]);

        Assert.Null(options.AssemblyPath);
        Assert.Equal("schema.md", options.OutputPath);
        Assert.Equal("docs/entities", options.DocsPath);
        Assert.True(options.UseTableNames);
        Assert.True(options.IncludeOwned);
        Assert.True(options.CollapseManyToMany);
        Assert.True(options.GenerateEntityDocs);
        Assert.False(options.ExcludeAudit);
        Assert.False(options.ListContexts);
        Assert.Empty(options.ExcludeEntities);
    }

    [Fact]
    public void Parse_WithValueOptions_AssignsTheirValues()
    {
        var options = CliOptions.Parse([
            "-a", "model.dll",
            "--startup-assembly", "startup.dll",
            "-c", "AppContext",
            "--output", "docs/schema.md",
            "-d", "docs/tables",
            "--audit-columns", "CreatedOn,ModifiedOn",
            "--exclude", "AuditLog,Secret"
        ]);

        Assert.Equal("model.dll", options.AssemblyPath);
        Assert.Equal("startup.dll", options.StartupAssemblyPath);
        Assert.Equal("AppContext", options.ContextName);
        Assert.Equal("docs/schema.md", options.OutputPath);
        Assert.Equal("docs/tables", options.DocsPath);
        Assert.Equal(["CreatedOn", "ModifiedOn"], options.AuditColumns);
        Assert.Equal(["AuditLog", "Secret"], options.ExcludeEntities);
    }

    [Fact]
    public void Parse_WithFeatureFlags_ChangesTheirDefaults()
    {
        var options = CliOptions.Parse([
            "--use-entity-names",
            "--exclude-audit",
            "--exclude-owned",
            "--expand-many-to-many",
            "--no-entity-docs",
            "--list-contexts"
        ]);

        Assert.False(options.UseTableNames);
        Assert.True(options.ExcludeAudit);
        Assert.False(options.IncludeOwned);
        Assert.False(options.CollapseManyToMany);
        Assert.False(options.GenerateEntityDocs);
        Assert.True(options.ListContexts);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Validate_WithoutAssembly_ReturnsError(bool listContexts)
    {
        var options = new CliOptions { ListContexts = listContexts };

        var valid = options.Validate(out var error);

        Assert.False(valid);
        Assert.Contains("--assembly is required", error);
    }

    [Fact]
    public void Validate_WithMissingAssembly_ReturnsError()
    {
        var path = Path.Combine(Path.GetTempPath(), $"missing-{Guid.NewGuid():N}.dll");
        var options = new CliOptions { AssemblyPath = path };

        var valid = options.Validate(out var error);

        Assert.False(valid);
        Assert.Contains(path, error);
    }

    [Fact]
    public void Validate_WithExistingAssembly_Succeeds()
    {
        var path = Path.GetTempFileName();
        try
        {
            var options = new CliOptions { AssemblyPath = path };

            Assert.True(options.Validate(out var error));
            Assert.Empty(error);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
