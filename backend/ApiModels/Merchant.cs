using Microsoft.AspNetCore.Mvc.ModelBinding;
using Swashbuckle.AspNetCore.Annotations;

namespace RUG.WebEng.Group30.Backend.ApiModels;

public class Merchant
{
    [BindNever]
    [SwaggerSchema(ReadOnly = true)]
    public long Id { get; init; }
    public required int RawMerchantId { get; set; }
    public required string MerchantCity { get; set; }
    public string? MerchantState { get; set; }
    public int? Zip { get; set; }
    public required int Mcc { get; set; }

    public static Merchant FromDatabase(Models.Merchant merchant) =>
        new()
        {
            Id = merchant.Id,
            RawMerchantId = merchant.RawMerchantId,
            MerchantCity = merchant.MerchantCity,
            MerchantState = merchant.MerchantState,
            Zip = merchant.Zip,
            Mcc = merchant.Mcc
        };

    public Models.Merchant ToDatabase()=>
        new Models.Merchant
        {
            RawMerchantId = this.RawMerchantId,
            MerchantCity = this.MerchantCity,
            MerchantState = this.MerchantState,
            Zip = this.Zip,
            Mcc = this.Mcc
        };
}
