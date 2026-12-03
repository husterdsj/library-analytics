using Grpc.Net.Client;
using Library.Contracts;
using Library.Service.Data;
using Library.Service.Data.Seeding;
using Library.Service.Grpc;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Library.IntegrationTests.Data;

public class GrpcTestFixture : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly WebApplicationFactory<LibraryAnalyticsGrpcService> _factory;
    private readonly GrpcChannel _channel;

    public LibraryAnalytics.LibraryAnalyticsClient Client { get; }

    public GrpcTestFixture()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        _factory = new WebApplicationFactory<LibraryAnalyticsGrpcService>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");

                builder.ConfigureServices(services =>
                {
                    services.RemoveAll<LibraryDbContext>();
                    services.RemoveAll<DbContextOptions<LibraryDbContext>>();
                    services.RemoveAll<
                        IDbContextOptionsConfiguration<LibraryDbContext>>();

                    services.AddDbContext<LibraryDbContext>(options =>
                        options.UseSqlite(_connection));
                });
            });

        using (var scope = _factory.Services.CreateScope())
        {
            var context = scope.ServiceProvider
                .GetRequiredService<LibraryDbContext>();

            context.Database.EnsureCreated();

            LibraryDataSeeder.Seed(context);
        }

        _channel = GrpcChannel.ForAddress(
            _factory.Server.BaseAddress,
            new GrpcChannelOptions
            {
                HttpHandler = _factory.Server.CreateHandler()
            });

        Client = new LibraryAnalytics.LibraryAnalyticsClient(_channel);
    }

    public void Dispose()
    {
        _channel.Dispose();
        _factory.Dispose();
        _connection.Dispose();
    }
}
