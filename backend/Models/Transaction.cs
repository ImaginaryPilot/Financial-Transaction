namespace RUG.WebEng.Group30.Backend.Models;

using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

// Indexes to optimize common queries for analytics and filtering
[Index(nameof(Date))]
[Index(nameof(ClientId))]
[Index(nameof(MerchantId))]
[Index(nameof(CardId))]
[Index(nameof(Amount))]
[Index(nameof(UseChip))]
[Index(nameof(ClientId), nameof(Date))]
public class Transaction
{
    [Key] // Indicates this is the primary key of the table
    public long Id { get; init; }

    [Required]
    public required DateTime Date { get; set; }

    [Required]
    public required int ClientId { get; set; }

    [Required]
    public required int CardId { get; set; }

    [Required]
    public required decimal Amount { get; set; }

    [Required]
    public required string UseChip { get; set; }

    public string? Errors { get; set; }
    public long MerchantId { get; set; }
    public Merchant Merchant { get; set; }
}
