namespace RUG.WebEng.Group30.Backend.Models;

using System.ComponentModel.DataAnnotations;

public class Merchant
{
    [Key]
    public long Id { get; init; }

    [Required]
    public required int RawMerchantId { get; set; }

    [Required]
    public required string MerchantCity { get; set; }

    public string? MerchantState { get; set; }

    public string? Zip { get; set; }

    [Required]
    public required int Mcc { get; set; }

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}