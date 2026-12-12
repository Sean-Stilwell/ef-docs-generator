using Microsoft.EntityFrameworkCore;

namespace EfDocsGenerator.Tests;

internal enum BlogStatus
{
    Draft,
    Published
}

internal sealed class Blog
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public BlogStatus Status { get; set; }
    public decimal Rating { get; set; }
    public Guid ExternalId { get; set; }
    public byte[] Payload { get; set; } = [];
    public List<string> HiddenAlerts { get; set; } = [];
    public DateTime CreatedAt { get; set; }
    public Address Address { get; set; } = new();
    public BlogProfile? Profile { get; set; }
    public ICollection<Post> Posts { get; set; } = [];
}

internal sealed class Address
{
    public string City { get; set; } = string.Empty;
}

internal sealed class BlogProfile
{
    public int BlogId { get; set; }
    public string Summary { get; set; } = string.Empty;
    public Blog Blog { get; set; } = null!;
}

internal sealed class Post
{
    public long Id { get; set; }
    public int BlogId { get; set; }
    public DateOnly PublishedOn { get; set; }
    public bool IsFeatured { get; set; }
    public Blog Blog { get; set; } = null!;
    public ICollection<PostTag> PostTags { get; set; } = [];
}

internal sealed class Tag
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ICollection<PostTag> PostTags { get; set; } = [];
}

internal sealed class PostTag
{
    public long PostId { get; set; }
    public int TagId { get; set; }
    public Post Post { get; set; } = null!;
    public Tag Tag { get; set; } = null!;
}

internal sealed class DocumentationTestContext(DbContextOptions<DocumentationTestContext> options)
    : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Blog>(entity =>
        {
            entity.ToTable("blog-posts", "app");
            entity.HasKey(blog => blog.Id);
            entity.Property(blog => blog.Name)
                .IsRequired()
                .HasComment("The blog display name.");
            entity.Property(blog => blog.Rating).HasColumnType("decimal(10,2)");
            entity.Property(blog => blog.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(blog => blog.HiddenAlerts)
                .HasConversion(
                    values => string.Join(',', values),
                    value => value.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());
            entity.HasIndex(blog => blog.Name).IsUnique().HasDatabaseName("IX_blog-posts_Name");
            entity.OwnsOne(blog => blog.Address, owned =>
            {
                owned.ToTable("blog-addresses", "app");
                owned.Property(address => address.City).HasColumnName("City");
            });
        });

        modelBuilder.Entity<BlogProfile>(entity =>
        {
            entity.ToTable("blog_profiles", "app");
            entity.HasKey(profile => profile.BlogId);
            entity.HasOne(profile => profile.Blog)
                .WithOne(blog => blog.Profile)
                .HasForeignKey<BlogProfile>(profile => profile.BlogId);
        });

        modelBuilder.Entity<Post>(entity =>
        {
            entity.ToTable("posts", "app");
            entity.HasKey(post => post.Id);
            entity.HasOne(post => post.Blog)
                .WithMany(blog => blog.Posts)
                .HasForeignKey(post => post.BlogId);
        });

        modelBuilder.Entity<Tag>(entity =>
        {
            entity.ToTable("tags", "app");
            entity.HasKey(tag => tag.Id);
        });

        modelBuilder.Entity<PostTag>(entity =>
        {
            entity.ToTable("post_tags", "app");
            entity.HasKey(postTag => new { postTag.PostId, postTag.TagId });
            entity.HasOne(postTag => postTag.Post)
                .WithMany(post => post.PostTags)
                .HasForeignKey(postTag => postTag.PostId);
            entity.HasOne(postTag => postTag.Tag)
                .WithMany(tag => tag.PostTags)
                .HasForeignKey(postTag => postTag.TagId);
        });
    }
}

internal static class DocumentationTestContextFactory
{
    public static DocumentationTestContext Create()
    {
        var options = new DbContextOptionsBuilder<DocumentationTestContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;

        return new DocumentationTestContext(options);
    }
}
