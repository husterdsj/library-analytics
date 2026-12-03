using Library.Service.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Library.IntegrationTests.Data;

/// <summary>
/// inmemory db for testing
/// </summary>
public class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connection;

    public LibraryDbContext Context { get; }

    public TestDatabase()
    {
        _connection = new SqliteConnection(
            "Data Source=:memory:");

        _connection.Open();

        var options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseSqlite(_connection)
            .Options;

        Context = new LibraryDbContext(options);

        Context.Database.EnsureCreated();
    }
    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}
