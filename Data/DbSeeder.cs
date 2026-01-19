using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Data;

public static class DbSeeder
{
    /// <summary>
    /// Seeds the database with sample books if the database is empty
    /// </summary>
    public static async Task SeedDataAsync(LibraryContext context)
    {
        // Ensure database is created and migrations are applied
        await context.Database.MigrateAsync();

        // Check if books already exist
        if (await context.Books.AnyAsync())
        {
            return; // Database already seeded
        }

        // Seed sample books
        var books = new List<Book>
        {
            new Book
            {
                Title = "Clean Code",
                Author = "Robert C. Martin",
                ISBN = "978-0132350884",
                PublishedDate = new DateTime(2008, 8, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Book
            {
                Title = "The Pragmatic Programmer",
                Author = "Andrew Hunt",
                ISBN = "978-0135957059",
                PublishedDate = new DateTime(2019, 9, 13, 0, 0, 0, DateTimeKind.Utc)
            },
            new Book
            {
                Title = "Design Patterns",
                Author = "Erich Gamma",
                ISBN = "978-0201633610",
                PublishedDate = new DateTime(1994, 10, 31, 0, 0, 0, DateTimeKind.Utc)
            },
            new Book
            {
                Title = "Domain-Driven Design",
                Author = "Eric Evans",
                ISBN = "978-0321125215",
                PublishedDate = new DateTime(2003, 8, 20, 0, 0, 0, DateTimeKind.Utc)
            },
            new Book
            {
                Title = "Refactoring",
                Author = "Martin Fowler",
                ISBN = "978-0134757599",
                PublishedDate = new DateTime(2018, 11, 19, 0, 0, 0, DateTimeKind.Utc)
            }
        };

        await context.Books.AddRangeAsync(books);
        await context.SaveChangesAsync();
    }
}
