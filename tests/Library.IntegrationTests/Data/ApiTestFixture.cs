using System;
using Library.Api.Clients;
using Library.Api.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;

namespace Library.IntegrationTests.Data;

public class ApiTestFixture : IDisposable
{
    private readonly WebApplicationFactory<BooksController> _factory;

    public Mock<ILibraryAnalyticsClient> AnalyticsClientMock { get; }

    public HttpClient Client { get; }

    public ApiTestFixture()
    {
        AnalyticsClientMock =
            new Mock<ILibraryAnalyticsClient>(MockBehavior.Strict);

        _factory = new WebApplicationFactory<BooksController>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");

                builder.UseSetting(
                    "GrpcServices:LibraryAnalytics:Address",
                    "https://localhost:7260");

                builder.ConfigureTestServices(services =>
                {
                    services.RemoveAll<ILibraryAnalyticsClient>();

                    services.AddSingleton(
                        AnalyticsClientMock.Object);
                });
            });

        Client = _factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false
            });
    }

    public void Dispose()
    {
        Client.Dispose();
        _factory.Dispose();
    }
}
