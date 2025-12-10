using Microsoft.AspNetCore.Mvc.ModelBinding;
using Swashbuckle.AspNetCore.Annotations;

namespace RUG.WebEng.Group30.Backend.ApiModels;

public class Transaction
{
    [BindNever]
    [SwaggerSchema(ReadOnly = true)]
    public long Id { get; init; }
    public required DateTime Date { get; set; }
    public required int ClientId { get; set; }
    public required int CardId { get; set; }
    public required decimal Amount { get; set; }
    public required string UseChip { get; set; }
    public string? Errors { get; set; }

    public Merchant Merchant { get; set; }

    public static Transaction FromDatabase(Models.Transaction transaction) =>
        new()
        {
            Id = transaction.Id,
            Date = transaction.Date,
            ClientId = transaction.ClientId,
            CardId = transaction.CardId,
            Amount = transaction.Amount,
            UseChip = transaction.UseChip,
            Errors = transaction.Errors, 
            Merchant = Merchant.FromDatabase(transaction.Merchant)
        };
}
