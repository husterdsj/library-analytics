using Library.Service.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Service.Data.Seeding;

/// <summary>
/// populate db with initial data
/// Sample data was generated with AI assistance.
/// </summary>
public class LibraryDataSeeder
{
    public static void Seed(DbContext context)
    {
        SeedBooks(context);
        SeedBorrowers(context);
        SeedLendingActivities(context);

        context.SaveChanges();
    }

    private static void SeedBooks(DbContext context)
    {
        var books = new List<Book>
        {
            new()
            {
                Id = 1,
                Title = "Clean Code",
                Author = "Robert C. Martin",
                PageCount = 464
            },
            new()
            {
                Id = 2,
                Title = "The Pragmatic Programmer",
                Author = "Andrew Hunt, David Thomas",
                PageCount = 352
            },
            new()
            {
                Id = 3,
                Title = "Design Patterns",
                Author = "Erich Gamma et al.",
                PageCount = 395
            },
            new()
            {
                Id = 4,
                Title = "Domain-Driven Design",
                Author = "Eric Evans",
                PageCount = 560
            },
            new()
            {
                Id = 5,
                Title = "Refactoring",
                Author = "Martin Fowler",
                PageCount = 448
            },
            new()
            {
                Id = 6,
                Title = "The Clean Coder",
                Author = "Robert C. Martin",
                PageCount = 256
            }
        };

        var existingIds = context.Set<Book>()
            .Select(x => x.Id)
            .ToHashSet();

        context.Set<Book>().AddRange(
            books.Where(x => !existingIds.Contains(x.Id)));
    }

    private static void SeedBorrowers(DbContext context)
    {
        var borrowers = new List<Borrower>
        {
            new() { Id = 1, Name = "Erik Andersson" },
            new() { Id = 2, Name = "Anna Johansson" },
            new() { Id = 3, Name = "Johan Karlsson" },
            new() { Id = 4, Name = "Emma Nilsson" },
            new() { Id = 5, Name = "Oscar Lindberg" }
        };

        var existingIds = context.Set<Borrower>()
            .Select(x => x.Id)
            .ToHashSet();

        context.Set<Borrower>().AddRange(
            borrowers.Where(x => !existingIds.Contains(x.Id)));
    }

    private static void SeedLendingActivities(DbContext context)
    {
        var activities = new List<LendingActivity>
        {
            CreateActivity(1, 1, 1, UtcDate(1, 1), UtcDate(1, 11)),
            CreateActivity(2, 2, 1, UtcDate(1, 12), UtcDate(1, 20)),
            CreateActivity(3, 3, 1, UtcDate(2, 1), UtcDate(2, 11)),
            CreateActivity(4, 1, 2, UtcDate(1, 5), UtcDate(1, 15)),
            CreateActivity(5, 2, 2, UtcDate(1, 16), UtcDate(1, 24)),
            CreateActivity(6, 1, 3, UtcDate(2, 1), UtcDate(2, 11)),
            CreateActivity(7, 4, 3, UtcDate(2, 12), UtcDate(2, 26)),
            CreateActivity(8, 2, 4, UtcDate(1, 1), UtcDate(1, 9)),
            CreateActivity(9, 5, 4, UtcDate(2, 1), UtcDate(2, 11)),
            CreateActivity(10, 1, 1, UtcDate(3, 1), UtcDate(3, 11)),

            // Active lending activity.
            CreateActivity(11, 3, 2, UtcDate(3, 1), null),

            // Zero-duration activity to validate reading-pace handling.
            CreateActivity(12, 5, 3, UtcDate(3, 1), UtcDate(3, 1))
        };

        var existingIds = context.Set<LendingActivity>()
            .Select(x => x.Id)
            .ToHashSet();

        context.Set<LendingActivity>().AddRange(
            activities.Where(x => !existingIds.Contains(x.Id)));
    }

    private static LendingActivity CreateActivity(
        int id,
        int bookId,
        int borrowerId,
        DateTime borrowedAt,
        DateTime? returnedAt)
    {
        return new LendingActivity
        {
            Id = id,
            BookId = bookId,
            BorrowerId = borrowerId,
            BorrowedAt = borrowedAt,
            ReturnedAt = returnedAt
        };
    }

    private static DateTime UtcDate(int month, int day)
    {
        return new DateTime(
            2026, month, day, 0, 0, 0, DateTimeKind.Utc);
    }
}
