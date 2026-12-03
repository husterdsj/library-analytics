using Library.Service.Models;

namespace Library.Service.Services;

public interface ILibraryAnalyticsService
{
    Task<IReadOnlyList<MostBorrowedBook>>
            GetMostBorrowedBooksAsync(
                int limit,
                CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MostActiveBorrower>>
        GetMostActiveBorrowersAsync(
            DateTime from,
            DateTime to,
            int limit,
            CancellationToken cancellationToken = default);

    Task<ReadingPace> GetReadingPaceAsync(
        int borrowerId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RelatedBook>>
        GetRelatedBooksAsync(
            int bookId,
            int limit,
            CancellationToken cancellationToken = default);
}
