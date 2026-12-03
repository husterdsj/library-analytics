using System;

namespace Library.Service.Models;

public class ReadingPace
{
    public int BorrowerId { get; set; }

    /// <summary>
    /// pages read per day. Null when no valid completed lendings.
    /// </summary>
    public double? PagesPerDay { get; set; }

    public int CompletedLendingCount { get; set; }

    public long TotalPages { get; set; }

    public double TotalReadingDays { get; set; }
}
