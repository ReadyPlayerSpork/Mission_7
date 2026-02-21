using Microsoft.EntityFrameworkCore;
using Mission_7.Models;

namespace Mission_7.Data;

/// <summary>
/// The database context is the main class EF Core uses to communicate with the SQLite database.
/// It exposes DbSet properties (Movies, Categories) that represent the tables we can query and modify.
/// </summary>
public class MovieDbContext : DbContext
{
    public MovieDbContext(DbContextOptions<MovieDbContext> options)
        : base(options)
    {
    }

    // DbSet<Movie> maps to the "Movies" table in the database.
    public DbSet<Movie> Movies { get; set; }

    // DbSet<Category> maps to the "Categories" table in the database.
    public DbSet<Category> Categories { get; set; }

    // OnModelCreating lets us fine-tune how EF Core maps our C# classes to the database schema.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure the Movie entity to match the existing "Movies" table in Joel's database.
        modelBuilder.Entity<Movie>(entity =>
        {
            // Tell EF Core that MovieId is the primary key (matches the "MovieId" column in SQLite).
            entity.HasKey(e => e.MovieId);

            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.Director).HasMaxLength(200);
            entity.Property(e => e.Rating).HasMaxLength(10);
            entity.Property(e => e.LentTo).HasMaxLength(100);
            entity.Property(e => e.Notes).HasMaxLength(25);

            // Define the one-to-many relationship: one Category has many Movies.
            // HasOne/WithMany sets up the FK so EF Core can JOIN the tables correctly.
            entity.HasOne(e => e.Category)
                  .WithMany(c => c.Movies)
                  .HasForeignKey(e => e.CategoryId);
        });

        // Configure the Category entity to match the "Categories" table.
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId);
            entity.Property(e => e.CategoryName).HasMaxLength(100).IsRequired();
        });
    }
}