using Library.Contracts;

namespace Library.Api.Clients;

public interface ILibraryAnalyticsClient
{
    Task<MostBorrowedBooksResponse> GetMostBorrowedBooksAsync(int limit, CancellationToken cancellationToken = default);

    Task<MostActiveBorrowersResponse> GetMostActiveBorrowersAsync(DateTime fromInclusive, DateTime toExclusive, int limit, CancellationToken cancellationToken = default);

    Task<ReadingPaceResponse> GetReadingPaceAsync(int borrowerId, CancellationToken cancellationToken = default);

    Task<RelatedBooksResponse> GetRelatedBooksAsync(int bookId, int limit, CancellationToken cancellationToken = default);
}
