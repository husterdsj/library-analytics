using Library.Api.Controllers;
using Library.Contracts;
using Library.Service.Data;
using Library.Service.Data.Seeding;
using Library.Service.Grpc;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Library.SystemTests.Data;

public class SystemTestFixture : IDisposable
{

    private readonly SqliteConnection _connection;

    private readonly WebApplicationFactory<
        LibraryAnalyticsGrpcService> _serviceFactory;

    private readonly WebApplicationFactory<
        BooksController> _apiFactory;

    public HttpClient Client { get; }


    public SystemTestFixture()
    {
        _connection = new SqliteConnection(
            "Data Source=:memory:");

        _connection.Open();

        // Start the actual gRPC application.
        _serviceFactory =
            new WebApplicationFactory<LibraryAnalyticsGrpcService>()
                .WithWebHostBuilder(builder =>
                {
                    builder.UseEnvironment("Testing");

                    builder.ConfigureTestServices(services =>
                    {
                        services.RemoveAll<LibraryDbContext>();

                        services.RemoveAll<
                            DbContextOptions<LibraryDbContext>>();

                        services.RemoveAll<
                            IDbContextOptionsConfiguration<
                                LibraryDbContext>>();

                        services.AddDbContext<LibraryDbContext>(
                            options => options.UseSqlite(_connection));
                    });
                });

        // Initialize the isolated database.
        using (var scope = _serviceFactory.Services.CreateScope())
        {
            var context = scope.ServiceProvider
                .GetRequiredService<LibraryDbContext>();

            context.Database.EnsureCreated();

            LibraryDataSeeder.Seed(context);
        }

        // Start the actual REST application.
        _apiFactory = new WebApplicationFactory<BooksController>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");

            builder.UseSetting(
                "GrpcServices:LibraryAnalytics:Address",
                _serviceFactory.Server.BaseAddress.ToString());

            builder.ConfigureTestServices(services =>
            {
                services.AddGrpcClient<
                    LibraryAnalytics.LibraryAnalyticsClient>(
                        options =>
                        {
                            options.Address =
                                _serviceFactory.Server.BaseAddress;
                        })
                    .ConfigurePrimaryHttpMessageHandler(
                        () => _serviceFactory.Server.CreateHandler());
            });
        });

        Client = _apiFactory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false
            });
    }

    public void Dispose()
    {
        Client.Dispose();
        _apiFactory.Dispose();
        _serviceFactory.Dispose();
        _connection.Dispose();
    }
}
