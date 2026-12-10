using EfDocsGenerator.TestModels;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EfDocsGenerator.Tests;

public sealed class DbContextLoaderTests
{
    private static string FixtureAssemblyPath => typeof(ParameterlessContext).Assembly.Location;

    [Fact]
    public void FindDbContextTypes_ReturnsAllConcreteContexts()
    {
        using var loader = new DbContextLoader(FixtureAssemblyPath);

        var names = loader.FindDbContextTypes().Select(type => type.Name).Order().ToArray();

        Assert.Equal(["FactoryContext", "OptionsContext", "ParameterlessContext"], names);
    }

    [Fact]
    public void CreateDbContext_WithoutSelection_WhenSeveralExist_ThrowsHelpfulError()
    {
        using var loader = new DbContextLoader(FixtureAssemblyPath);

        var exception = Assert.Throws<InvalidOperationException>(() => loader.CreateDbContext());

        Assert.Contains("Multiple DbContext types found", exception.Message);
        Assert.Contains("ParameterlessContext", exception.Message);
    }

    [Theory]
    [InlineData("parameterlesscontext", "ParameterlessContext")]
    [InlineData("EfDocsGenerator.TestModels.OptionsContext", "OptionsContext")]
    [InlineData("FACTORYCONTEXT", "FactoryContext")]
    public void CreateDbContext_WithSupportedConstructionStrategy_CreatesSelectedContext(
        string contextName,
        string expectedTypeName)
    {
        using var loader = new DbContextLoader(FixtureAssemblyPath);
        using var context = loader.CreateDbContext(contextName);

        Assert.IsAssignableFrom<DbContext>(context);
        Assert.Equal(expectedTypeName, context.GetType().Name);
        Assert.NotEmpty(context.Model.GetEntityTypes());
    }

    [Fact]
    public void CreateDbContext_WithUnknownName_ListsAvailableContexts()
    {
        using var loader = new DbContextLoader(FixtureAssemblyPath);

        var exception = Assert.Throws<InvalidOperationException>(
            () => loader.CreateDbContext("MissingContext"));

        Assert.Contains("DbContext 'MissingContext' not found", exception.Message);
        Assert.Contains("OptionsContext", exception.Message);
    }
}
