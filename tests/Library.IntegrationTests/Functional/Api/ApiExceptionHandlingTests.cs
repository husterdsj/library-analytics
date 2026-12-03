using System.Net;
using System.Net.Http.Json;
using Grpc.Core;
using Library.IntegrationTests.Data;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Library.IntegrationTests.Functional.Api;

public class ApiExceptionHandlingTests
{
    [Theory]
    [InlineData(StatusCode.NotFound, HttpStatusCode.NotFound)]
    [InlineData(StatusCode.Unavailable, HttpStatusCode.ServiceUnavailable)]
    public async Task GetReadingPace_GrpcFails_ReturnsExpectedStatus(
            StatusCode grpcStatus,
            HttpStatusCode expectedStatus)
    {
        // Given
        using var fixture = new ApiTestFixture();

        fixture.AnalyticsClientMock
            .Setup(x => x.GetReadingPaceAsync(
                999,
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new RpcException(
                new Status(grpcStatus, "Test error")));

        // When
        var response = await fixture.Client.GetAsync(
            "/api/borrowers/999/reading-pace");

        // Then
        Assert.Equal(expectedStatus, response.StatusCode);

        var problem = await response.Content
            .ReadFromJsonAsync<ProblemDetails>();

        Assert.NotNull(problem);
        Assert.Equal((int)expectedStatus, problem.Status);
        Assert.True(problem.Extensions.ContainsKey("traceId"));

        Assert.Equal(
            "application/problem+json",
            response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task GetReadingPace_UnexpectedException_ReturnsSafeError()
    {
        // Given
        using var fixture = new ApiTestFixture();

        fixture.AnalyticsClientMock
            .Setup(x => x.GetReadingPaceAsync(
                1,
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException(
                "Sensitive internal error details"));

        // When
        var response = await fixture.Client.GetAsync(
            "/api/borrowers/1/reading-pace");

        // Then
        Assert.Equal(
            HttpStatusCode.InternalServerError,
            response.StatusCode);

        var problem = await response.Content
            .ReadFromJsonAsync<ProblemDetails>();

        Assert.NotNull(problem);
        Assert.Equal(500, problem.Status);
        Assert.Equal("An unexpected error occurred.", problem.Detail);

        var content = await response.Content.ReadAsStringAsync();

        Assert.DoesNotContain(
            "Sensitive internal error details",
            content);
    }
}
