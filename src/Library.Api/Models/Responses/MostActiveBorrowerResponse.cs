namespace Library.Api.Models.Responses;

public class MostActiveBorrowerResponse
{
    public int BorrowerId { get; set; }

    public required string Name { get; set; }

    public int BorrowCount { get; set; }
}
