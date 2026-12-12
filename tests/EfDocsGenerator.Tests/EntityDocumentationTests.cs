using Xunit;

namespace EfDocsGenerator.Tests;

public sealed class EntityDocumentationTests
{
    [Fact]
    public void GenerateEntityDocs_WritesMetadataColumnsIndexesAndRelationships()
    {
        using var temp = new TemporaryDirectory();
        using var context = DocumentationTestContextFactory.Create();
        var generator = new MermaidGenerator(new CliOptions { DocsPath = temp.Path });

        generator.GenerateEntityDocs(context);

        var blog = File.ReadAllText(System.IO.Path.Combine(temp.Path, "blog-posts.md"));
        Assert.Contains("# blog-posts", blog);
        Assert.Contains("**Schema:** `app`", blog);
        Assert.Contains("**Entity:** `Blog`", blog);
        Assert.Contains("## Primary Key", blog);
        Assert.Contains("- `Id`", blog);
        Assert.Contains("| `Name` | `TEXT` | No |  |  | The blog display name. |", blog);
        Assert.Contains("| `Rating` | `decimal(10,2)` | No", blog);
        Assert.Contains("| `CreatedAt` | `TEXT` | No |  | CURRENT_TIMESTAMP |", blog);
        Assert.Contains("| `IX_blog-posts_Name` | `Name` | Yes |", blog);

        var post = File.ReadAllText(System.IO.Path.Combine(temp.Path, "posts.md"));
        Assert.Contains("| `BlogId` | `INTEGER` | No | FK->blog-posts", post);
        Assert.Contains("**posts** (`BlogId`) -> **blog-posts** (`Id`)", post);
    }

    [Fact]
    public void GenerateEntityDocs_WritesSortedIndexAndHonorsExclusions()
    {
        using var temp = new TemporaryDirectory();
        using var context = DocumentationTestContextFactory.Create();
        var options = new CliOptions
        {
            DocsPath = temp.Path,
            ExcludeEntities = ["Tag"],
            IncludeOwned = false
        };

        new MermaidGenerator(options).GenerateEntityDocs(context);

        var index = File.ReadAllText(System.IO.Path.Combine(temp.Path, "README.md"));
        Assert.DoesNotContain("[tags]", index);
        Assert.DoesNotContain("[blog-addresses]", index);
        Assert.True(
            index.IndexOf("[blog-posts]", StringComparison.Ordinal) <
            index.IndexOf("[posts]", StringComparison.Ordinal));
        Assert.False(File.Exists(System.IO.Path.Combine(temp.Path, "tags.md")));
    }

    [Fact]
    public void GenerateEntityDocs_WhenRegenerated_PreservesNotesSection()
    {
        using var temp = new TemporaryDirectory();
        using var context = DocumentationTestContextFactory.Create();
        var generator = new MermaidGenerator(new CliOptions { DocsPath = temp.Path });
        generator.GenerateEntityDocs(context);
        var blogPath = System.IO.Path.Combine(temp.Path, "blog-posts.md");
        var firstOutput = File.ReadAllText(blogPath);
        var customNotes = "<!-- NOTES_START -->\nOwner: data platform\n\nReview quarterly.\n<!-- NOTES_END -->";
        var edited = firstOutput.Replace(
            "<!-- NOTES_START -->\r\n<!-- Add your notes here. This section is preserved when regenerating. -->\r\n<!-- NOTES_END -->",
            customNotes,
            StringComparison.Ordinal);
        edited = edited.Replace(
            "<!-- NOTES_START -->\n<!-- Add your notes here. This section is preserved when regenerating. -->\n<!-- NOTES_END -->",
            customNotes,
            StringComparison.Ordinal);
        File.WriteAllText(blogPath, edited);

        generator.GenerateEntityDocs(context);

        var regenerated = File.ReadAllText(blogPath);
        Assert.Contains(customNotes, regenerated);
        Assert.DoesNotContain("Add your notes here", regenerated);
    }

    [Fact]
    public void GenerateEntityDocs_WithAuditExclusion_OmitsAuditColumn()
    {
        using var temp = new TemporaryDirectory();
        using var context = DocumentationTestContextFactory.Create();
        var options = new CliOptions
        {
            DocsPath = temp.Path,
            ExcludeAudit = true,
            AuditColumns = ["createdat"]
        };

        new MermaidGenerator(options).GenerateEntityDocs(context);

        var blog = File.ReadAllText(System.IO.Path.Combine(temp.Path, "blog-posts.md"));
        Assert.DoesNotContain("CreatedAt", blog);
    }

    private sealed class TemporaryDirectory : IDisposable
    {
        public TemporaryDirectory()
        {
            Path = System.IO.Path.Combine(
                System.IO.Path.GetTempPath(),
                $"ef-docs-generator-tests-{Guid.NewGuid():N}");
            Directory.CreateDirectory(Path);
        }

        public string Path { get; }

        public void Dispose()
        {
            if (Directory.Exists(Path))
            {
                Directory.Delete(Path, recursive: true);
            }
        }
    }
}
