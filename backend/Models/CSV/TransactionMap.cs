namespace RUG.WebEng.Group30.Backend.Models;

using System.ComponentModel.DataAnnotations;
using CsvHelper.Configuration;

public sealed class TransactionMap : ClassMap<CSVTransaction>
{
    public TransactionMap()
    {
        Map(m => m.Id).Name("id");
        Map(m => m.Date).Name("date");
        Map(m => m.Client_Id).Name("client_id");
        Map(m => m.Card_Id).Name("card_id");
        Map(m => m.Amount).Name("amount");
        Map(m => m.Use_Chip).Name("use_chip");
        Map(m => m.Merchant_Id).Name("merchant_id");
        Map(m => m.Merchant_City).Name("merchant_city");
        Map(m => m.Merchant_State).Name("merchant_state");
        Map(m => m.Zip).Name("zip");
        Map(m => m.Mcc).Name("mcc");
        Map(m => m.Errors).Name("errors");
    }
}