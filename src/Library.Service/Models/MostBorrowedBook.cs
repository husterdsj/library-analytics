using System;

namespace Library.Service.Models;

public class MostBorrowedBook
{
    public int BookId { get; set; }

    public required string Title { get; set; }

    public required string Author { get; set; }

    public int BorrowCount { get; set; }
}
