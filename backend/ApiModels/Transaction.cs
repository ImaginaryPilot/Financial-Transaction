using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Swashbuckle.AspNetCore.Annotations;

namespace RUG.WebEng.Group30.Backend.ApiModels;

public class DeleteCountResponse
{
    public int DeletedCount { get; set; }

    public object ToCSV() => new { DeletedCount };
}

public class Transaction
{
    [BindNever]
    [SwaggerSchema(ReadOnly = true)]
    public long Id { get; init; }

    [Required]
    public required DateTime Date { get; set; }

    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "ClientId must be a positive number")]
    public required int ClientId { get; set; }

    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "CardId must be a positive number")]
    public required int CardId { get; set; }

    [Required]
    public required decimal Amount { get; set; }

    [Required]
    [RegularExpression("^(Online Transaction|Swipe Transaction)$", ErrorMessage = "UseChip must be either 'Online Transaction' or 'Swipe Transaction'")]
    public required string UseChip { get; set; }

    public string? Errors { get; set; }

    [Required]
    public required Merchant Merchant { get; set; }

    public static Transaction FromDatabase(Models.Transaction transaction) =>
        new()
        {
            Id = transaction.Id,
            Date = transaction.Date,
            ClientId = transaction.ClientId,
            CardId = transaction.CardId,
            Amount = Math.Round(transaction.Amount, 2),
            UseChip = transaction.UseChip,
            Errors = transaction.Errors ?? string.Empty,
            Merchant = Merchant.FromDatabase(transaction.Merchant)
        };

    public Models.Transaction ToDatabase() =>
        new Models.Transaction
        {
            Date = this.Date,
            ClientId = this.ClientId,
            CardId = this.CardId,
            Amount = this.Amount,
            UseChip = this.UseChip,
            Errors = this.Errors,
            Merchant = this.Merchant.ToDatabase()
        };
    public object ToCSV() => new
    {
        Id,
        Date,
        ClientId,
        CardId,
        Amount,
        UseChip,
        Errors,
        MerchantId = Merchant.Id,
        RawMerchantId = Merchant.RawMerchantId,
        MerchantCity = Merchant.MerchantCity,
        MerchantState = Merchant.MerchantState ?? string.Empty,
        Zip = Merchant.Zip,
        Mcc = Merchant.Mcc
    };
}
