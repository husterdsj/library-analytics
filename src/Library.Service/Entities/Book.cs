namespace Library.Service.Entities;

public class Book
{
    public int Id { get; set; }

    public required string Title { get; set; }

    public required string Author { get; set; }

    public int PageCount { get; set; }

    public ICollection<LendingActivity> Lendings { get; set; } = new List<LendingActivity>();



}
