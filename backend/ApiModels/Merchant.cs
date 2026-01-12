using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Swashbuckle.AspNetCore.Annotations;

namespace RUG.WebEng.Group30.Backend.ApiModels;

public class Merchant
{
    [BindNever]
    [SwaggerSchema(ReadOnly = true)]
    public long Id { get; init; }

    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "RawMerchantId must be a positive number")]
    public required int RawMerchantId { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "MerchantCity must be between 1 and 100 characters")]
    public required string MerchantCity { get; set; }

    [StringLength(100, MinimumLength = 1, ErrorMessage = "MerchantState must be between 1 and 100 characters")]
    public string? MerchantState { get; set; }

    [Range(0, 99999, ErrorMessage = "Zip must be between 0 and 99999")]
    public int? Zip { get; set; }

    [Required]
    [Range(0, 9999, ErrorMessage = "MCC must be between 0 and 9999")]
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

    public Models.Merchant ToDatabase() =>
        new Models.Merchant
        {
            RawMerchantId = this.RawMerchantId,
            MerchantCity = this.MerchantCity,
            MerchantState = this.MerchantState,
            Zip = this.Zip,
            Mcc = this.Mcc
        };
    public object ToCSV() => new
    {
        Id,
        RawMerchantId,
        MerchantCity,
        MerchantState = MerchantState ?? string.Empty,
        Zip,
        Mcc
    };
}
