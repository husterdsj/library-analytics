using System.Net;
using System.Net.Http.Json;
using Library.Api.Models.Responses;
using Library.Contracts;
using Library.IntegrationTests.Data;
using Moq;

namespace Library.IntegrationTests.Functional.Api;

[Trait("Category", "Functional")]
public class BooksControllerTests
{
    [Fact]
    public async Task GetMostBorrowedBooks_ValidLimit_ReturnsOk()
    {
        // Given
        using var fixture = new ApiTestFixture();

        var grpcResponse = new MostBorrowedBooksResponse();

        grpcResponse.Books.Add(new MostBorrowedBookItem
        {
            BookId = 1,
            Title = "Clean Code",
            Author = "Robert C. Martin",
            BorrowCount = 4
        });

        fixture.AnalyticsClientMock
            .Setup(x => x.GetMostBorrowedBooksAsync(
                3,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(grpcResponse);

        // When
        var response = await fixture.Client.GetAsync(
            "/api/books/most-borrowed?limit=3");

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var books = await response.Content
            .ReadFromJsonAsync<List<MostBorrowedBookResponse>>();

        Assert.NotNull(books);

        var book = Assert.Single(books);

        Assert.Equal(1, book.BookId);
        Assert.Equal("Clean Code", book.Title);
        Assert.Equal("Robert C. Martin", book.Author);
        Assert.Equal(4, book.BorrowCount);

        fixture.AnalyticsClientMock.Verify(
            x => x.GetMostBorrowedBooksAsync(
                3,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }


    [Fact]
    public async Task GetMostBorrowedBooks_InvalidLimit_ReturnsBadRequest()
    {
        // Given
        using var fixture = new ApiTestFixture();

        // When
        var response = await fixture.Client.GetAsync(
            "/api/books/most-borrowed?limit=0");

        // Then
        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);

        fixture.AnalyticsClientMock.Verify(
            x => x.GetMostBorrowedBooksAsync(
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

}
