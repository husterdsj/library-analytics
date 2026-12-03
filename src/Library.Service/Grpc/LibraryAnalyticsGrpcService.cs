using System;
using Grpc.Core;
using Library.Contracts;
using Library.Service.Services;

namespace Library.Service.Grpc;

/// <summary>
/// Exposes library analytics operations through gRPC.
/// </summary>
public class LibraryAnalyticsGrpcService : LibraryAnalytics.LibraryAnalyticsBase
{
    private readonly ILibraryAnalyticsService _analyticsService;

    public LibraryAnalyticsGrpcService(ILibraryAnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    public override async Task<MostBorrowedBooksResponse> GetMostBorrowedBooks(MostBorrowedBooksRequest request, ServerCallContext context)
    {
        var books = await _analyticsService
            .GetMostBorrowedBooksAsync(
                request.Limit,
                context.CancellationToken);

        var response = new MostBorrowedBooksResponse();

        response.Books.AddRange(books.Select(x =>
            new MostBorrowedBookItem
            {
                BookId = x.BookId,
                Title = x.Title,
                Author = x.Author,
                BorrowCount = x.BorrowCount
            }));

        return response;
    }

    public override async Task<MostActiveBorrowersResponse> GetMostActiveBorrowers(MostActiveBorrowersRequest request, ServerCallContext context)
    {
        if (request.FromInclusive is null ||
            request.ToExclusive is null)
        {
            throw new RpcException(new Status(
                StatusCode.InvalidArgument,
                "Both date range boundaries are required."));
        }

        var borrowers = await _analyticsService
            .GetMostActiveBorrowersAsync(
                request.FromInclusive.ToDateTime(),
                request.ToExclusive.ToDateTime(),
                request.Limit,
                context.CancellationToken);

        var response = new MostActiveBorrowersResponse();

        response.Borrowers.AddRange(borrowers.Select(x =>
            new MostActiveBorrowerItem
            {
                BorrowerId = x.BorrowerId,
                Name = x.Name,
                BorrowCount = x.BorrowCount
            }));

        return response;
    }

    public override async Task<ReadingPaceResponse> GetReadingPace(ReadingPaceRequest request, ServerCallContext context)
    {
        var result = await _analyticsService
            .GetReadingPaceAsync(
                request.BorrowerId,
                context.CancellationToken);

        var response = new ReadingPaceResponse
        {
            BorrowerId = result.BorrowerId,
            CompletedLendingCount = result.CompletedLendingCount,
            TotalPages = result.TotalPages,
            TotalReadingDays = result.TotalReadingDays
        };

        if (result.PagesPerDay.HasValue)
        {
            response.PagesPerDay = result.PagesPerDay.Value;
        }

        return response;
    }

    public override async Task<RelatedBooksResponse> GetRelatedBooks(RelatedBooksRequest request, ServerCallContext context)
    {
        var books = await _analyticsService
            .GetRelatedBooksAsync(
                request.BookId,
                request.Limit,
                context.CancellationToken);

        var response = new RelatedBooksResponse();

        response.Books.AddRange(books.Select(x =>
            new RelatedBookItem
            {
                BookId = x.BookId,
                Title = x.Title,
                Author = x.Author,
                SharedBorrowerCount = x.SharedBorrowerCount
            }));

        return response;
    }
}
