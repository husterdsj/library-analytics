using Library.Api.Clients;
using Library.Api.Exceptions;
using Library.Contracts;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services
    .AddGrpcClient<LibraryAnalytics.LibraryAnalyticsClient>(
        (services, options) =>
        {
            var configuration =
                services.GetRequiredService<IConfiguration>();

            var grpcAddress = configuration
                ["GrpcServices:LibraryAnalytics:Address"]
                ?? throw new InvalidOperationException(
                    "Library analytics gRPC service address is missing.");

            options.Address = new Uri(grpcAddress);
        });

builder.Services.AddScoped<ILibraryAnalyticsClient, LibraryAnalyticsClient>();

// global exception
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// since not needed
//app.UseHttpsRedirection();
//app.UseAuthorization();

app.MapControllers();

app.Run();
