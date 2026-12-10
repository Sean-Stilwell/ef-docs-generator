using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EfDocsGenerator.TestModels;

public sealed class FixtureEntity
{
    public int Id { get; set; }
}

public sealed class ParameterlessContext : DbContext
{
    public DbSet<FixtureEntity> Entities => Set<FixtureEntity>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlite("Data Source=:memory:");
}

public sealed class OptionsContext(DbContextOptions<OptionsContext> options) : DbContext(options)
{
    public DbSet<FixtureEntity> Entities => Set<FixtureEntity>();
}

public sealed class FactoryContext(DbContextOptions<FactoryContext> options) : DbContext(options)
{
    public DbSet<FixtureEntity> Entities => Set<FixtureEntity>();
}

public sealed class FactoryContextFactory : IDesignTimeDbContextFactory<FactoryContext>
{
    public FactoryContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<FactoryContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;

        return new FactoryContext(options);
    }
}
