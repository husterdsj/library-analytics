using System;

namespace Library.Service.Models;

public class MostActiveBorrower
{
    public int BorrowerId { get; set; }

    public required string Name { get; set; }

    public int BorrowCount { get; set; }
}
