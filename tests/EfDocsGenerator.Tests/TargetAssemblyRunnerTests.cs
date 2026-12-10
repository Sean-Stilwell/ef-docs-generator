using Xunit;

namespace EfDocsGenerator.Tests;

public sealed class TargetAssemblyRunnerTests
{
    [Fact]
    public void Run_WithNewerEfCoreAndAspNetCoreDependencies_GeneratesValidMermaid()
    {
        var fixtureAssembly = Path.Combine(
            AppContext.BaseDirectory,
            "CompatibilityModels",
            "EfDocsGenerator.CompatibilityTestModels.dll");
        var outputDirectory = Path.Combine(Path.GetTempPath(), $"ef-docs-compat-{Guid.NewGuid():N}");
        var outputPath = Path.Combine(outputDirectory, "schema.md");

        try
        {
            var result = TargetAssemblyRunner.Run(new CliOptions
            {
                AssemblyPath = fixtureAssembly,
                ContextName = "CompatibilityContext",
                OutputPath = outputPath,
                GenerateEntityDocs = false
            });

            var output = File.ReadAllText(outputPath);
            Assert.Equal(0, result);
            Assert.Contains("compatibility_entities {", output);
            Assert.Contains("string HiddenAlerts", output);
            Assert.DoesNotContain("list`1 HiddenAlerts", output);
        }
        finally
        {
            if (Directory.Exists(outputDirectory))
            {
                Directory.Delete(outputDirectory, recursive: true);
            }
        }
    }
}
