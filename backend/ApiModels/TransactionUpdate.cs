using System.ComponentModel.DataAnnotations;

namespace RUG.WebEng.Group30.Backend.ApiModels;

public class TransactionUpdate
{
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
   [Range(0, int.MaxValue, ErrorMessage = "MerchantId must be a positive number")]
   public required int MerchantId { get; set; }
}