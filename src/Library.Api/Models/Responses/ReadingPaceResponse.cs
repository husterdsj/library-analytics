namespace Library.Api.Models.Responses;

public class ReadingPaceResponse
{
    public int BorrowerId { get; set; }

    public double? PagesPerDay { get; set; }

    public int CompletedLendingCount { get; set; }

    public long TotalPages { get; set; }

    public double TotalReadingDays { get; set; }
}
