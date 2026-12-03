using System.Net;
using System.Net.Http.Json;
using Library.Api.Models.Responses;
using Library.Contracts;
using Library.IntegrationTests.Data;
using Moq;

namespace Library.IntegrationTests.Functional.Api;

[Trait("Category", "Functional")]
public class BorrowersControllerTests
{
    [Theory]
    [InlineData("GET")]
    [InlineData("QUERY")]
    public async Task GetMostActiveBorrowers_ValidDateRange_ReturnsOk(
           string method)
    {
        // Given
        using var fixture = new ApiTestFixture();

        var fromInclusive = new DateTime(
            2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        var toExclusive = new DateTime(
            2026, 4, 1, 0, 0, 0, DateTimeKind.Utc);

        var grpcResponse = new MostActiveBorrowersResponse();

        grpcResponse.Borrowers.Add(new MostActiveBorrowerItem
        {
            BorrowerId = 1,
            Name = "Erik Andersson",
            BorrowCount = 4
        });

        fixture.AnalyticsClientMock
            .Setup(x => x.GetMostActiveBorrowersAsync(
                fromInclusive,
                toExclusive,
                10,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(grpcResponse);

        using var request = method == "GET"
            ? new HttpRequestMessage(
                HttpMethod.Get,
                "/api/borrowers/most-active" +
                "?from=2026-01-01&to=2026-03-31&limit=10")
            : new HttpRequestMessage(
                new HttpMethod("QUERY"),
                "/api/borrowers/most-active")
            {
                Content = JsonContent.Create(new
                {
                    From = "2026-01-01",
                    To = "2026-03-31",
                    Limit = 10
                })
            };

        // When
        var response = await fixture.Client.SendAsync(request);

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var borrowers = await response.Content
            .ReadFromJsonAsync<List<MostActiveBorrowerResponse>>();

        Assert.NotNull(borrowers);

        var borrower = Assert.Single(borrowers);

        Assert.Equal(1, borrower.BorrowerId);
        Assert.Equal("Erik Andersson", borrower.Name);
        Assert.Equal(4, borrower.BorrowCount);

        fixture.AnalyticsClientMock.Verify(
            x => x.GetMostActiveBorrowersAsync(
                fromInclusive,
                toExclusive,
                10,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
