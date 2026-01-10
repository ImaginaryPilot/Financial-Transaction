namespace RUG.WebEng.Group30.Backend.Models.CSV;

using System.ComponentModel.DataAnnotations;
using CsvHelper;
using CsvHelper.Configuration;

public sealed class TransactionMap : ClassMap<CSVTransaction>
{
    public TransactionMap()
    {
        Map(m => m.Id).Name("id");
        Map(m => m.Date).Name("date");
        Map(m => m.ClientId).Name("client_id");
        Map(m => m.CardId).Name("card_id");
        Map(m => m.Amount).Name("amount");
        Map(m => m.UseChip).Name("use_chip");
        Map(m => m.MerchantId).Name("merchant_id");
        Map(m => m.MerchantCity).Name("merchant_city");
        Map(m => m.MerchantState).Name("merchant_state");
        Map(m => m.Zip).Name("zip");
        Map(m => m.Mcc).Name("mcc");
        Map(m => m.Errors).Name("errors");
    }
}