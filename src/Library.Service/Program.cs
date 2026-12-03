
using Library.Service.Data;
using Library.Service.Data.Seeding;
using Library.Service.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddGrpc();

var connectionString = builder.Configuration
    .GetConnectionString("LibraryDatabase")
    ?? throw new InvalidOperationException(
        "Library database connection string is missing.");

builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlite(connectionString).UseSeeding((context, _) =>
    {
        LibraryDataSeeder.Seed(context);
    }));

builder.Services.AddScoped<ILibraryAnalyticsService, LibraryAnalyticsService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();
