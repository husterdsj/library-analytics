using System;
using Google.Protobuf.WellKnownTypes;
using Library.Contracts;
using Library.IntegrationTests.Data;

namespace Library.IntegrationTests.Functional.Grpc;

[Trait("Category", "Functional")]
public class LibraryAnalyticsGrpcTests : IClassFixture<GrpcTestFixture>
{
    private readonly GrpcTestFixture _fixture;

    public LibraryAnalyticsGrpcTests(GrpcTestFixture fixture)
    {
        _fixture = fixture;
    }


    [Fact]
    public async Task GetMostBorrowedBooks_ValidRequest_ReturnsRankedBooks()
    {
        // Given
        var request = new MostBorrowedBooksRequest
        {
            Limit = 3
        };

        // When
        var response = await _fixture.Client
            .GetMostBorrowedBooksAsync(request);

        // Then
        Assert.Equal(3, response.Books.Count);

        Assert.Equal(
            new[] { 1, 2, 3 },
            response.Books.Select(x => x.BookId).ToArray());

        Assert.Equal(
            new[] { 4, 3, 2 },
            response.Books.Select(x => x.BorrowCount).ToArray());

        Assert.Equal("Clean Code", response.Books[0].Title);
    }

    [Fact]
    public async Task GetMostActiveBorrowers_ValidDateRange_ReturnsRankedBorrowers()
    {
        // Given
        var request = new MostActiveBorrowersRequest
        {
            FromInclusive = Timestamp.FromDateTime(
                new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)),

            ToExclusive = Timestamp.FromDateTime(
                new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc)),

            Limit = 10
        };

        // When
        var response = await _fixture.Client
            .GetMostActiveBorrowersAsync(request);

        // Then
        Assert.Equal(4, response.Borrowers.Count);

        Assert.Equal(
            new[] { 1, 2, 3, 4 },
            response.Borrowers.Select(x => x.BorrowerId).ToArray());

        Assert.Equal(
            new[] { 4, 3, 3, 2 },
            response.Borrowers.Select(x => x.BorrowCount).ToArray());
    }

    [Fact]
    public async Task GetReadingPace_CompletedLendingActivities_ReturnsReadingPace()
    {
        // Given
        var request = new ReadingPaceRequest
        {
            BorrowerId = 1
        };

        // When
        var response = await _fixture.Client
            .GetReadingPaceAsync(request);

        // Then
        Assert.Equal(1, response.BorrowerId);
        Assert.True(response.HasPagesPerDay);
        Assert.Equal(44.08, response.PagesPerDay, 2);
        Assert.Equal(4, response.CompletedLendingCount);
        Assert.Equal(1675L, response.TotalPages);
        Assert.Equal(38d, response.TotalReadingDays);
    }


    [Fact]
    public async Task GetReadingPace_NoLendingActivities_ReturnsAbsentReadingPace()
    {
        // Given
        var request = new ReadingPaceRequest
        {
            BorrowerId = 5
        };

        // When
        var response = await _fixture.Client
            .GetReadingPaceAsync(request);

        // Then
        Assert.Equal(5, response.BorrowerId);
        Assert.False(response.HasPagesPerDay);
        Assert.Equal(0, response.CompletedLendingCount);
        Assert.Equal(0L, response.TotalPages);
        Assert.Equal(0d, response.TotalReadingDays);
    }

    [Fact]
    public async Task GetRelatedBooks_ValidBookId_ReturnsRankedBooks()
    {
        // Given
        var request = new RelatedBooksRequest
        {
            BookId = 1,
            Limit = 10
        };

        // When
        var response = await _fixture.Client
            .GetRelatedBooksAsync(request);

        // Then
        Assert.Equal(4, response.Books.Count);

        Assert.Equal(
            new[] { 2, 3, 4, 5 },
            response.Books.Select(x => x.BookId).ToArray());

        Assert.Equal(
            new[] { 2, 2, 1, 1 },
            response.Books.Select(x => x.SharedBorrowerCount).ToArray());
    }
}
