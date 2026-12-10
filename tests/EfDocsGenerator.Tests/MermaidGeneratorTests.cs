using Xunit;

namespace EfDocsGenerator.Tests;

public sealed class MermaidGeneratorTests
{
    [Fact]
    public void Generate_RendersEntitiesTypesKeysAndRelationships()
    {
        using var context = DocumentationTestContextFactory.Create();
        var generator = new MermaidGenerator(new CliOptions());

        var output = generator.Generate(context);

        Assert.Contains("# Database Schema", output);
        Assert.Contains("blog_posts {", output);
        Assert.Contains("int Id \"PK\"", output);
        Assert.Contains("enum Status", output);
        Assert.Contains(" Rating", output);
        Assert.Contains("uuid ExternalId", output);
        Assert.Contains("binary Payload", output);
        Assert.Contains("string HiddenAlerts", output);
        Assert.DoesNotContain("list`1 HiddenAlerts", output);
        Assert.Contains("blog_posts ||--o{ posts : \"BlogId\"", output);
        Assert.Contains("blog_posts ||--|| blog_profiles : \"BlogId\"", output);
    }

    [Fact]
    public void Generate_WithEntityNames_UsesClrNames()
    {
        using var context = DocumentationTestContextFactory.Create();
        var generator = new MermaidGenerator(new CliOptions { UseTableNames = false });

        var output = generator.Generate(context);

        Assert.Contains("Blog {", output);
        Assert.Contains("Blog ||--o{ Post : \"BlogId\"", output);
        Assert.DoesNotContain("blog_posts {", output);
    }

    [Fact]
    public void Generate_WithAuditAndEntityExclusions_OmitsMatchingMembers()
    {
        using var context = DocumentationTestContextFactory.Create();
        var options = new CliOptions
        {
            ExcludeAudit = true,
            AuditColumns = ["createdat"],
            ExcludeEntities = ["tag"]
        };

        var output = new MermaidGenerator(options).Generate(context);

        Assert.DoesNotContain("CreatedAt", output);
        Assert.DoesNotContain($"{Environment.NewLine}    tags {{", output);
        Assert.Contains("posts {", output);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, false)]
    public void Generate_WithOwnedTypeOption_ControlsOwnedEntity(bool includeOwned, bool expected)
    {
        using var context = DocumentationTestContextFactory.Create();
        var generator = new MermaidGenerator(new CliOptions { IncludeOwned = includeOwned });

        var output = generator.Generate(context);

        Assert.Equal(expected, output.Contains("blog_addresses {", StringComparison.Ordinal));
    }

    [Fact]
    public void Generate_WithManyToManyOption_ControlsJoinRelationships()
    {
        using var context = DocumentationTestContextFactory.Create();

        var collapsed = new MermaidGenerator(new CliOptions { CollapseManyToMany = true })
            .Generate(context);
        var expanded = new MermaidGenerator(new CliOptions { CollapseManyToMany = false })
            .Generate(context);

        Assert.Contains("post_tags {", collapsed);
        Assert.DoesNotContain("posts ||--o{ post_tags : \"PostId\"", collapsed);
        Assert.DoesNotContain("tags ||--o{ post_tags : \"TagId\"", collapsed);
        Assert.Contains("posts ||--o{ post_tags : \"PostId\"", expanded);
        Assert.Contains("tags ||--o{ post_tags : \"TagId\"", expanded);
    }
}
