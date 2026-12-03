using System;
using Library.IntegrationTests.Data;
using Library.Service.Data.Seeding;
using Library.Service.Services;

namespace Library.IntegrationTests.Services;

public class MostBorrowedBooksTests
{
    [Fact]
    public async Task GetMostBorrowedBooksAsync_WithLending_ReturnsRankedBooks()
    {
        // Given
        using var database = new TestDatabase();

        LibraryDataSeeder.Seed(database.Context);

        var service = new LibraryAnalyticsService(
            database.Context);

        // When
        var result = await service.GetMostBorrowedBooksAsync(10);

        // Then
        Assert.Equal(5, result.Count);

        Assert.Equal(1, result[0].BookId);
        Assert.Equal("Clean Code", result[0].Title);
        Assert.Equal(4, result[0].BorrowCount);

        Assert.Equal(
            new[] { 1, 2, 3, 5, 4 },
            result.Select(x => x.BookId).ToArray());

        Assert.Equal(
            new[] { 4, 3, 2, 2, 1 },
            result.Select(x => x.BorrowCount).ToArray());
    }

    [Fact]
    public async Task GetMostBorrowedBooksAsync_EmptyDatabase_ReturnsEmptyResults()
    {
        // Given
        using var database = new TestDatabase();

        var service = new LibraryAnalyticsService(database.Context);

        // When
        var result = await service.GetMostBorrowedBooksAsync(10);

        // Then
        Assert.Empty(result);
    }


    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(101)]
    [InlineData(int.MaxValue)]
    public async Task GetMostBorrowedBooksAsync_WithInvalidLimit_ThrowsException(
    int limit)
    {
        // Given
        using var database = new TestDatabase();

        var service = new LibraryAnalyticsService(database.Context);

        // Then
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => service.GetMostBorrowedBooksAsync(limit));
    }
}
