using System;
using Library.Service.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Service.Data;

/// <summary>
/// access library db
/// manage relationships
/// </summary>
public class LibraryDbContext : DbContext
{
    public LibraryDbContext(
        DbContextOptions<LibraryDbContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();

    public DbSet<Borrower> Borrowers => Set<Borrower>();

    public DbSet<LendingActivity> LendingActivities
        => Set<LendingActivity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(LibraryDbContext).Assembly);
    }
}
