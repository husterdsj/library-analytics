using System.ComponentModel.DataAnnotations;

namespace Library.Api.Models.Requests;

public class MostActiveBorrowersRequest
{
    [Required]
    public DateOnly? From { get; set; }

    [Required]
    public DateOnly? To { get; set; }

    [Range(1, 100)]
    public int Limit { get; set; } = 10;
}
