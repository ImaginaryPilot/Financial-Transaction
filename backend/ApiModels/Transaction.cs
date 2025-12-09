using Microsoft.AspNetCore.Mvc.ModelBinding;
using Swashbuckle.AspNetCore.Annotations;

namespace RUG.WebEng.Group30Project.Backend.ApiModels;

public class Transaction
{
    [BindNever]
    [SwaggerSchema(ReadOnly = true)]
    public int Id { get; init; }
    public required DateTime Date { get; set; }
    public required int ClientId { get; set; }
    public required int CardId { get; set; }
    public required float Amount { get; set; }
}
