using Microsoft.EntityFrameworkCore;
using MovieCatalogApp.Models;

namespace MovieCatalogApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Movie> Movies => Set<Movie>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Movie>()
            .HasOne(m => m.AddedByUser)
            .WithMany(u => u.Movies)
            .HasForeignKey(m => m.AddedByUserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
