namespace Library.Api.Models.Responses;

public class RelatedBookResponse
{
    public int BookId { get; set; }

    public required string Title { get; set; }

    public required string Author { get; set; }

    public int SharedBorrowerCount { get; set; }
}
