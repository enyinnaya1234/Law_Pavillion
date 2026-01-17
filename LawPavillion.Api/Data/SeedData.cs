using LawPavillion.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LawPavillion.Api.Data;

public static class SeedData
{
    public static async Task InitializeAsync(ApplicationDbContext context, CancellationToken cancellationToken = default)
    {
        // Create the database on first run without requiring migrations.
        await context.Database.EnsureCreatedAsync(cancellationToken);

        // Seed only once to avoid duplicates on restarts.
        if (await context.Books.AnyAsync(cancellationToken))
        {
            return;
        }

        var books = new List<Book>
        {
            new()
            {
                Title = "Clean Code",
                Author = "Robert C. Martin",
                ISBN = "9780132350884",
                PublishedDate = new DateTime(2008, 8, 1)
            },
            new()
            {
                Title = "The Pragmatic Programmer",
                Author = "Andrew Hunt, David Thomas",
                ISBN = "9780201616224",
                PublishedDate = new DateTime(1999, 10, 20)
            },
            new()
            {
                Title = "Designing Data-Intensive Applications",
                Author = "Martin Kleppmann",
                ISBN = "9781449373320",
                PublishedDate = new DateTime(2017, 3, 16)
            }
        };

        context.Books.AddRange(books);
        await context.SaveChangesAsync(cancellationToken);
    }
}

