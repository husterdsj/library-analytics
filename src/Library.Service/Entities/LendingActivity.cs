namespace Library.Service.Entities;

public class LendingActivity
{
    public int Id { get; set; }

    public int BookId { get; set; }

    public int BorrowerId { get; set; }

    public DateTime BorrowedAt { get; set; }

    public DateTime? ReturnedAt { get; set; }

    public Book Book { get; set; } = null!;

    public Borrower Borrower { get; set; } = null!;
}
