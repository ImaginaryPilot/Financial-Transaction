namespace RUG.WebEng.Group30.Backend.Models;

using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

// Indexes to optimize common queries for analytics endpoints
[Index(nameof(MerchantCity))]
[Index(nameof(MerchantState))]
public class Merchant
{
    [Key]
    public long Id { get; init; }

    [Required]
    public required int RawMerchantId { get; set; }

    [Required]
    public required string MerchantCity { get; set; }

    public string? MerchantState { get; set; }

    public int? Zip { get; set; }

    [Required]
    public required int Mcc { get; set; }

}