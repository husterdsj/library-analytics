using System;
using Library.Service.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.Service.Data.Configurations;

public class LendingActivityConfiguration : IEntityTypeConfiguration<LendingActivity>
{
    public void Configure(EntityTypeBuilder<LendingActivity> builder)
    {
        builder.HasOne(x => x.Book)
            .WithMany(x => x.Lendings)
            .HasForeignKey(x => x.BookId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Borrower)
            .WithMany(x => x.Lendings)
            .HasForeignKey(x => x.BorrowerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.BorrowedAt);

        builder.ToTable("LendingActivities", table =>
        {
            table.HasCheckConstraint(
                "CK_LendingActivities_ReturnedAt",
                "ReturnedAt IS NULL OR ReturnedAt >= BorrowedAt");
        });
    }
}
