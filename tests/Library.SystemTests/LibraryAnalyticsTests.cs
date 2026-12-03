using System;
using System.Net;
using System.Net.Http.Json;
using Library.Api.Models.Responses;
using Library.SystemTests.Data;

namespace Library.SystemTests;

[Trait("Category", "System")]
public class LibraryAnalyticsTests : IClassFixture<SystemTestFixture>
{
    private readonly SystemTestFixture _fixture;

    public LibraryAnalyticsTests(SystemTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task GetMostBorrowedBooks_ReturnsRankedBooks()
    {
        // Given
        const string url =
            "/api/books/most-borrowed?limit=3";

        // When
        var response = await _fixture.Client.GetAsync(url);

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var books = await response.Content
            .ReadFromJsonAsync<List<MostBorrowedBookResponse>>();

        Assert.NotNull(books);
        Assert.Equal(3, books.Count);

        Assert.Equal(1, books[0].BookId);
        Assert.Equal("Clean Code", books[0].Title);
        Assert.Equal(4, books[0].BorrowCount);

        Assert.Equal(
            new[] { 1, 2, 3 },
            books.Select(x => x.BookId).ToArray());
    }


    [Fact]
    public async Task GetMostActiveBorrowers_ReturnsRankedBorrowers()
    {
        // Given
        const string url =
            "/api/borrowers/most-active" +
            "?from=2026-01-01&to=2026-03-31&limit=3";

        // When
        var response = await _fixture.Client.GetAsync(url);

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var borrowers = await response.Content
            .ReadFromJsonAsync<List<MostActiveBorrowerResponse>>();

        Assert.NotNull(borrowers);
        Assert.Equal(3, borrowers.Count);

        Assert.Equal(1, borrowers[0].BorrowerId);
        Assert.Equal("Erik Andersson", borrowers[0].Name);
        Assert.Equal(4, borrowers[0].BorrowCount);

        Assert.Equal(
            new[] { 1, 2, 3 },
            borrowers.Select(x => x.BorrowerId).ToArray());
    }

    [Fact]
    public async Task GetReadingPace_ReturnsCalculatedReadingPace()
    {
        // Given
        const string url = "/api/borrowers/1/reading-pace";

        // When
        var response = await _fixture.Client.GetAsync(url);

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content
            .ReadFromJsonAsync<ReadingPaceResponse>();

        Assert.NotNull(result);
        Assert.Equal(1, result.BorrowerId);
        Assert.Equal(4, result.CompletedLendingCount);
        Assert.Equal(1675L, result.TotalPages);
        Assert.Equal(38d, result.TotalReadingDays);

        Assert.NotNull(result.PagesPerDay);
        Assert.Equal(44.08, result.PagesPerDay.Value, 2);
    }

    [Fact]
    public async Task GetRelatedBooks_ReturnsRankedRelatedBooks()
    {
        // Given
        const string url =
            "/api/books/1/related-books?limit=3";

        // When
        var response = await _fixture.Client.GetAsync(url);

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var books = await response.Content
            .ReadFromJsonAsync<List<RelatedBookResponse>>();

        Assert.NotNull(books);
        Assert.Equal(3, books.Count);

        Assert.Equal(
            new[] { 2, 3, 4 },
            books.Select(x => x.BookId).ToArray());

        Assert.Equal(
            new[] { 2, 2, 1 },
            books.Select(x => x.SharedBorrowerCount).ToArray());

        Assert.DoesNotContain(books, x => x.BookId == 1);
    }
}
