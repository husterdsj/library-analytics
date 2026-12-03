using System;
using Library.IntegrationTests.Data;
using Library.Service.Data.Seeding;
using Library.Service.Services;

namespace Library.IntegrationTests.Services;

public class ReadingPaceTests
{
    [Fact]
    public async Task GetReadingPaceAsync_CompletedActivities_ReturnsCorrectReadingPace()
    {
        // Given
        using var database = new TestDatabase();

        LibraryDataSeeder.Seed(database.Context);

        var service = new LibraryAnalyticsService(database.Context);

        // When
        var result = await service.GetReadingPaceAsync(1);

        // Then
        Assert.Equal(1, result.BorrowerId);
        Assert.Equal(4, result.CompletedLendingCount);
        Assert.Equal(1675L, result.TotalPages);
        Assert.Equal(38d, result.TotalReadingDays);

        Assert.NotNull(result.PagesPerDay);
        Assert.Equal(44.08, result.PagesPerDay.Value, 2);

    }

    [Fact]
    public async Task GetReadingPaceAsync_UnknownBorrower_ThrowsException()
    {
        // Given
        using var database = new TestDatabase();

        var service = new LibraryAnalyticsService(database.Context);

        // Then
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.GetReadingPaceAsync(999));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public async Task GetReadingPaceAsync_InvalidBorrowerId_ThrowsException(
    int borrowerId)
    {
        // Given
        using var database = new TestDatabase();

        var service = new LibraryAnalyticsService(database.Context);

        // Then
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => service.GetReadingPaceAsync(borrowerId));
    }

    [Fact]
    public async Task GetReadingPaceAsync_NoActivities_ReturnsNullReadingPace()
    {
        // Given
        using var database = new TestDatabase();

        LibraryDataSeeder.Seed(database.Context);

        var service = new LibraryAnalyticsService(database.Context);

        // When
        var result = await service.GetReadingPaceAsync(5);

        // Then
        Assert.Equal(5, result.BorrowerId);
        Assert.Equal(0, result.CompletedLendingCount);
        Assert.Equal(0L, result.TotalPages);
        Assert.Equal(0d, result.TotalReadingDays);
        Assert.Null(result.PagesPerDay);
    }
}