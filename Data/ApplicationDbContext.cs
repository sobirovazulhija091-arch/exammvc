using Microsoft.EntityFrameworkCore;
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }   
      public DbSet<Post> Posts{get;set;}
      public DbSet<Tag> Tags{get;set;}
      public DbSet<All> Alls{get;set;}

protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Post>()
        .HasMany(p => p.Tags)
        .WithMany(t => t.Posts);
        modelBuilder.Entity<All>()
    .HasKey(x => new { x.PostId, x.TagId });

     modelBuilder.Entity<All>()
    .HasOne(x => x.Post)
    .WithMany(p => p.Alls)
    .HasForeignKey(x => x.PostId);

    modelBuilder.Entity<All>()
    .HasOne(x => x.Tag)
    .WithMany(t => t.Alls)
    .HasForeignKey(x => x.TagId);

}

}