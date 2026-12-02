namespace Library.Service.Entities;

/// <summary>
/// borrower entity
/// </summary>
public class Borrower
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public ICollection<LendingActivity> Lendings { get; set; } = new List<LendingActivity>();
}
