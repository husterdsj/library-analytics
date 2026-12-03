namespace Library.Api.Models.Responses;

public class MostBorrowedBookResponse
{
    public int BookId { get; set; }

    public required string Title { get; set; }

    public required string Author { get; set; }

    public int BorrowCount { get; set; }
}
