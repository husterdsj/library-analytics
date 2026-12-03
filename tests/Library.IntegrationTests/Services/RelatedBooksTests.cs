using System;
using Library.IntegrationTests.Data;
using Library.Service.Data.Seeding;
using Library.Service.Services;

namespace Library.IntegrationTests.Services;

public class RelatedBooksTests
{
    [Fact]
    public async Task GetRelatedBooksAsync_SharedBorrowers_ReturnsRankedBooks()
    {
        // Given
        using var database = new TestDatabase();

        LibraryDataSeeder.Seed(database.Context);

        var service = new LibraryAnalyticsService(database.Context);

        // When
        var result = await service.GetRelatedBooksAsync(1, 10);

        // Then
        Assert.Equal(4, result.Count);

        Assert.Equal(
            new[] { 2, 3, 4, 5 },
            result.Select(x => x.BookId).ToArray());

        Assert.Equal(
            new[] { 2, 2, 1, 1 },
            result.Select(x => x.SharedBorrowerCount).ToArray());

        Assert.DoesNotContain(result, x => x.BookId == 1);
    }

    [Fact]
    public async Task GetRelatedBooksAsync_Limit_ReturnsLimitedResults()
    {
        // Given
        using var database = new TestDatabase();

        LibraryDataSeeder.Seed(database.Context);

        var service = new LibraryAnalyticsService(database.Context);

        // When
        var result = await service.GetRelatedBooksAsync(1, 2);

        // Then
        Assert.Equal(2, result.Count);
        Assert.Equal(2, result[0].BookId);
        Assert.Equal(3, result[1].BookId);
    }


    [Fact]
    public async Task GetRelatedBooksAsync_NeverBorrowedBook_ReturnsEmptyResults()
    {
        // Given
        using var database = new TestDatabase();

        LibraryDataSeeder.Seed(database.Context);

        var service = new LibraryAnalyticsService(database.Context);

        // When
        var result = await service.GetRelatedBooksAsync(6, 10);

        // Then
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetRelatedBooksAsync_UnknownBook_ThrowsException()
    {
        // Given
        using var database = new TestDatabase();

        var service = new LibraryAnalyticsService(database.Context);

        // When & Then
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.GetRelatedBooksAsync(999, 10));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetRelatedBooksAsync_InvalidBookId_ThrowsException(
        int bookId)
    {
        // Given
        using var database = new TestDatabase();

        var service = new LibraryAnalyticsService(database.Context);

        // When & Then
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => service.GetRelatedBooksAsync(bookId, 10));
    }

}
