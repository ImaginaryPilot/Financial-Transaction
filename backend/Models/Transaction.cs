namespace RUG.WebEng.Group30Project.Backend.Models;

using System.ComponentModel.DataAnnotations;

public class Transaction
{
    [Key] // Indicates this is the primary key of the table
    public int Id { get; init; }

    [Required]
    public required DateTime Date { get; set; }
    public required int ClientId { get; set; }
    public required int CardId { get; set; }
    public required float Amount { get; set; }
}
