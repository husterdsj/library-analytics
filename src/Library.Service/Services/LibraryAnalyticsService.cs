using System;
using Library.Service.Data;
using Library.Service.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.Service.Services;

public class LibraryAnalyticsService : ILibraryAnalyticsService
{
    private readonly LibraryDbContext _dbContext;

    public LibraryAnalyticsService(LibraryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<MostActiveBorrower>> GetMostActiveBorrowersAsync(DateTime from, DateTime to, int limit, CancellationToken cancellationToken = default)
    {
        ValidateLimit(limit);
        ValidateDateRange(from, to);

        return await _dbContext.LendingActivities
            .Where(x => x.BorrowedAt >= from &&
                        x.BorrowedAt < to)
            .GroupBy(x => new
            {
                x.BorrowerId,
                x.Borrower.Name
            })
            .Select(x => new MostActiveBorrower
            {
                BorrowerId = x.Key.BorrowerId,
                Name = x.Key.Name,
                BorrowCount = x.Count()
            })
            .OrderByDescending(x => x.BorrowCount)
            .ThenBy(x => x.BorrowerId)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MostBorrowedBook>> GetMostBorrowedBooksAsync(int limit, CancellationToken cancellationToken = default)
    {
        ValidateLimit(limit);

        return await _dbContext.Books
            .Where(x => x.Lendings.Any())
            .Select(x => new MostBorrowedBook
            {
                BookId = x.Id,
                Title = x.Title,
                Author = x.Author,
                BorrowCount = x.Lendings.Count
            })
            .OrderByDescending(x => x.BorrowCount)
            .ThenBy(x => x.BookId)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }

    public async Task<ReadingPace> GetReadingPaceAsync(int borrowerId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(borrowerId);

        var borrowerExists = await _dbContext.Borrowers
            .AnyAsync(x => x.Id == borrowerId, cancellationToken);

        if (!borrowerExists)
        {
            throw new KeyNotFoundException(
                $"Borrower with ID {borrowerId} was not found.");
        }

        var activities = await _dbContext.LendingActivities
            .Where(x => x.BorrowerId == borrowerId &&
                        x.ReturnedAt.HasValue &&
                        x.ReturnedAt.Value > x.BorrowedAt)
            .Select(x => new
            {
                x.Book.PageCount,
                x.BorrowedAt,
                x.ReturnedAt
            })
            .ToListAsync(cancellationToken);

        long totalPages = 0;
        double totalReadingDays = 0;

        foreach (var activity in activities)
        {
            cancellationToken.ThrowIfCancellationRequested();

            totalPages += activity.PageCount;

            totalReadingDays +=
                (activity.ReturnedAt!.Value -
                 activity.BorrowedAt).TotalDays;
        }

        return new ReadingPace
        {
            BorrowerId = borrowerId,
            CompletedLendingCount = activities.Count,
            TotalPages = totalPages,
            TotalReadingDays = totalReadingDays,
            PagesPerDay = totalReadingDays > 0
                ? totalPages / totalReadingDays
                : null
        };
    }

    public async Task<IReadOnlyList<RelatedBook>> GetRelatedBooksAsync(int bookId, int limit, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bookId);

        ValidateLimit(limit);

        var bookExists = await _dbContext.Books
            .AnyAsync(x => x.Id == bookId, cancellationToken);

        if (!bookExists)
        {
            throw new KeyNotFoundException(
                $"Book with ID {bookId} was not found.");
        }

        var borrowerIds = _dbContext.LendingActivities
            .Where(x => x.BookId == bookId)
            .Select(x => x.BorrowerId)
            .Distinct();

        return await _dbContext.LendingActivities
            .Where(x => x.BookId != bookId &&
                        borrowerIds.Contains(x.BorrowerId))
            .GroupBy(x => new
            {
                x.BookId,
                x.Book.Title,
                x.Book.Author
            })
            .Select(x => new RelatedBook
            {
                BookId = x.Key.BookId,
                Title = x.Key.Title,
                Author = x.Key.Author,
                SharedBorrowerCount = x
                    .Select(a => a.BorrowerId)
                    .Distinct()
                    .Count()
            })
            .OrderByDescending(x => x.SharedBorrowerCount)
            .ThenBy(x => x.BookId)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }

    private static void ValidateLimit(int limit)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(limit, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(limit, 100);
    }

    private static void ValidateDateRange(
    DateTime from,
    DateTime to)
    {
        if (from >= to)
        {
            throw new ArgumentException(
                "The start date must be earlier than the end date.",
                nameof(to));
        }
    }
}
