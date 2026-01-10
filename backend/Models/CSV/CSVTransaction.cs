namespace RUG.WebEng.Group30.Backend.Models.CSV;

using System.ComponentModel.DataAnnotations;

public class CSVTransaction
{
    public long Id { get; set; }
    public DateTime Date { get; set; }
    public int ClientId { get; set; }
    public int CardId { get; set; }
    public required string Amount { get; set; }
    public required string UseChip { get; set; }
    public int MerchantId { get; set; }
    public required string MerchantCity { get; set; }
    public required string MerchantState { get; set; }
    public int? Zip { get; set; }
    public int Mcc { get; set; }
    public required string Errors { get; set; }
}