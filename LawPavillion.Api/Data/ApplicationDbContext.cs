using LawPavillion.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LawPavillion.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(user => user.Username)
            .IsUnique();

        modelBuilder.Entity<Book>()
            .Property(book => book.Title)
            .HasMaxLength(200);

        modelBuilder.Entity<Book>()
            .Property(book => book.Author)
            .HasMaxLength(200);

        modelBuilder.Entity<Book>()
            .Property(book => book.ISBN)
            .HasMaxLength(50);
    }
}

