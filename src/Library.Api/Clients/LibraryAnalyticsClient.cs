using Google.Protobuf.WellKnownTypes;
using Library.Contracts;

namespace Library.Api.Clients;

public class LibraryAnalyticsClient : ILibraryAnalyticsClient
{
    private readonly LibraryAnalytics.LibraryAnalyticsClient _client;

    public LibraryAnalyticsClient(LibraryAnalytics.LibraryAnalyticsClient client)
    {
        _client = client;
    }


    public async Task<MostActiveBorrowersResponse> GetMostActiveBorrowersAsync(DateTime fromInclusive, DateTime toExclusive, int limit, CancellationToken cancellationToken = default)
    {
        var request = new MostActiveBorrowersRequest
        {
            FromInclusive = Timestamp.FromDateTime(fromInclusive),
            ToExclusive = Timestamp.FromDateTime(toExclusive),
            Limit = limit
        };

        return await _client.GetMostActiveBorrowersAsync(request, cancellationToken: cancellationToken);
    }

    public async Task<MostBorrowedBooksResponse> GetMostBorrowedBooksAsync(int limit, CancellationToken cancellationToken = default)
    {
        var request = new MostBorrowedBooksRequest
        {
            Limit = limit
        };

        return await _client.GetMostBorrowedBooksAsync(request, cancellationToken: cancellationToken);
    }

    public async Task<ReadingPaceResponse> GetReadingPaceAsync(int borrowerId, CancellationToken cancellationToken = default)
    {
        var request = new ReadingPaceRequest
        {
            BorrowerId = borrowerId
        };

        return await _client.GetReadingPaceAsync(request, cancellationToken: cancellationToken);
    }

    public async Task<RelatedBooksResponse> GetRelatedBooksAsync(int bookId, int limit, CancellationToken cancellationToken = default)
    {
        var request = new RelatedBooksRequest
        {
            BookId = bookId,
            Limit = limit
        };

        return await _client.GetRelatedBooksAsync(request, cancellationToken: cancellationToken);
    }
}
