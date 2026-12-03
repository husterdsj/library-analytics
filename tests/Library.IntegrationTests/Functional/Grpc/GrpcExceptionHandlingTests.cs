using System;
using Grpc.Core;
using Library.Contracts;
using Library.IntegrationTests.Data;

namespace Library.IntegrationTests.Functional.Grpc;

[Trait("Category", "Functional")]
public class GrpcExceptionHandlingTests : IClassFixture<GrpcTestFixture>
{
    private readonly GrpcTestFixture _fixture;

    public GrpcExceptionHandlingTests(GrpcTestFixture fixture)
    {
        _fixture = fixture;
    }


    [Fact]
    public async Task GetMostBorrowedBooks_WithInvalidLimit_ReturnsInvalidArgument()
    {
        // Given
        var request = new MostBorrowedBooksRequest
        {
            Limit = 0
        };

        // When
        var exception = await Assert.ThrowsAsync<RpcException>(
            async () => await _fixture.Client
                .GetMostBorrowedBooksAsync(request));

        // Then
        Assert.Equal(
            StatusCode.InvalidArgument,
            exception.StatusCode);
    }

    [Fact]
    public async Task GetReadingPace_WithUnknownBorrower_ReturnsNotFound()
    {
        // Given
        var request = new ReadingPaceRequest
        {
            BorrowerId = 999
        };

        // When
        var exception = await Assert.ThrowsAsync<RpcException>(
            async () => await _fixture.Client
                .GetReadingPaceAsync(request));

        // Then
        Assert.Equal(
            StatusCode.NotFound,
            exception.StatusCode);
    }

    [Fact]
    public async Task GetRelatedBooks_WithUnknownBook_ReturnsNotFound()
    {
        // Given
        var request = new RelatedBooksRequest
        {
            BookId = 999,
            Limit = 10
        };

        // When
        var exception = await Assert.ThrowsAsync<RpcException>(
            async () => await _fixture.Client
                .GetRelatedBooksAsync(request));

        // Then
        Assert.Equal(
            StatusCode.NotFound,
            exception.StatusCode);
    }

    [Fact]
    public async Task GetRelatedBooks_WithInvalidBookId_ReturnsInvalidArgument()
    {
        // Given
        var request = new RelatedBooksRequest
        {
            BookId = 0,
            Limit = 10
        };

        // When
        var exception = await Assert.ThrowsAsync<RpcException>(
            async () => await _fixture.Client
                .GetRelatedBooksAsync(request));

        // Then
        Assert.Equal(
            StatusCode.InvalidArgument,
            exception.StatusCode);
    }

    [Fact]
    public async Task GetMostActiveBorrowers_WithoutDateRange_ReturnsInvalidArgument()
    {
        // Given
        var request = new MostActiveBorrowersRequest
        {
            Limit = 10
        };

        // When
        var exception = await Assert.ThrowsAsync<RpcException>(
            async () => await _fixture.Client
                .GetMostActiveBorrowersAsync(request));

        // Then
        Assert.Equal(
            StatusCode.InvalidArgument,
            exception.StatusCode);
    }
}
