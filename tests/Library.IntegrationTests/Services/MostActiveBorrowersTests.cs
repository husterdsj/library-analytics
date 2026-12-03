using System;
using Library.IntegrationTests.Data;
using Library.Service.Data.Seeding;
using Library.Service.Services;

namespace Library.IntegrationTests.Services;

public class MostActiveBorrowersTests
{
    [Fact]
    public async Task GetMostActiveBorrowersAsync_ValidDateRange_ReturnsRankedBorrowers()
    {
        // Given
        using var database = new TestDatabase();

        LibraryDataSeeder.Seed(database.Context);

        var service = new LibraryAnalyticsService(database.Context);

        var from = new DateTime(
            2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        var to = new DateTime(
            2026, 4, 1, 0, 0, 0, DateTimeKind.Utc);

        // When
        var result = await service.GetMostActiveBorrowersAsync(
                    from, to, 10);

        // Then
        Assert.Equal(4, result.Count);

        Assert.Equal(
            new[] { 1, 2, 3, 4 },
            result.Select(x => x.BorrowerId).ToArray());

        Assert.Equal(
            new[] { 4, 3, 3, 2 },
            result.Select(x => x.BorrowCount).ToArray());
    }


    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetMostActiveBorrowersAsync_InvalidDateRange_ThrowsException(
    int dayOffset)
    {
        // Given
        using var database = new TestDatabase();

        var service = new LibraryAnalyticsService(database.Context);

        var from = new DateTime(
            2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        var to = from.AddDays(dayOffset);

        // When & Then
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.GetMostActiveBorrowersAsync(
                from, to, 10));
    }
}
