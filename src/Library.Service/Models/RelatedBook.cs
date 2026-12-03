using System;

namespace Library.Service.Models;

public class RelatedBook
{
    public int BookId { get; set; }

    public required string Title { get; set; }

    public required string Author { get; set; }

    public int SharedBorrowerCount { get; set; }
}
