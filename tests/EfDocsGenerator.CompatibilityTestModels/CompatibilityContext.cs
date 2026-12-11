using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EfDocsGenerator.CompatibilityTestModels;

public sealed class AspNetCoreDependencyMarker : ComponentBase;

public sealed class CompatibilityEntity
{
    public int Id { get; set; }
    public List<string> HiddenAlerts { get; set; } = [];
}

public sealed class CompatibilityContext(DbContextOptions<CompatibilityContext> options) : DbContext(options)
{
    public DbSet<CompatibilityEntity> Entities => Set<CompatibilityEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CompatibilityEntity>(entity =>
        {
            entity.ToTable("compatibility_entities");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.HiddenAlerts)
                .HasConversion(
                    values => string.Join(',', values),
                    value => value.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());
        });
    }
}

public sealed class CompatibilityContextFactory : IDesignTimeDbContextFactory<CompatibilityContext>
{
    public CompatibilityContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<CompatibilityContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;

        return new CompatibilityContext(options);
    }
}
