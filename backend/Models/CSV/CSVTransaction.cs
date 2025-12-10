namespace RUG.WebEng.Group30.Backend.Models;

using System.ComponentModel.DataAnnotations;

public class CSVTransaction
{
    public long Id { get; set; }
    public DateTime Date { get; set; }
    public int ClientId { get; set; }
    public int CardId { get; set; }
    public string Amount { get; set; }
    public string UseChip { get; set; }
    public int MerchantId { get; set; }
    public string MerchantCity { get; set; }
    public string MerchantState { get; set; }
    public string Zip { get; set; }
    public int Mcc { get; set; }
    public string Errors { get; set; }
}