using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RUG.WebEng.Group30.Backend.Models;
using RUG.WebEng.Group30.Backend.Repositories;

namespace RUG.WebEng.Group30.Backend.Controllers;

[ApiController]
[Route("[controller]")]
public class MerchantsController : AbstractController
{
    private readonly MerchantRepository _merchants;

    public MerchantsController(MerchantRepository merchants)
    {
        _merchants = merchants;
    }


    /// <summary>
    /// Retrieves a list of merchants with optional filtering and pagination.
    /// </summary>
    /// <remarks>
    /// Supports filtering by various merchant attributes and pagination through limit and offset.
    /// </remarks>
    [HttpGet]
    [Produces("application/json", "text/csv")]
    [ProducesResponseType(typeof(IAsyncEnumerable<ApiModels.Merchant>), 200)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    public async Task<ActionResult<IAsyncEnumerable<ApiModels.Merchant>>> GetListAsync(
        [FromQuery] Models.Paging<Merchant> paging,
        [FromQuery] RequestModels.Filter filter
    )
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var merchants = Models.IApiQuery<Merchant>.ApplyAll(_merchants.SimpleCollection, filter, paging);

        return Ok(merchants
                    .AsAsyncEnumerable()
                    .Select(ApiModels.Merchant.FromDatabase)
                );
    }

    /// <summary>
    /// Retrieves a single merchant by its ID.
    /// </summary>
    /// <remarks>
    /// Returns the merchant details if found; otherwise, returns a 404 Not Found response.
    /// </remarks>
    [HttpGet("{id}")]
    [Produces("application/json", "text/csv")]
    [ProducesResponseType(typeof(ApiModels.Merchant), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<ActionResult<ApiModels.Merchant>> GetMerchantAsync(int id) =>
        await _merchants.FindAsync(id) switch
        {
            null => NotFound(),
            var merchant => Ok(ApiModels.Merchant.FromDatabase(merchant))
        };

    public class RequestModels
    {
        public class Filter : Models.IApiQuery<Merchant>
        {
            /// <summary>Filter by merchant category code (MCC)</summary>
            public int? Mcc { get; set; }

            /// <summary>Filter by ZIP code</summary>
            public int? Zip { get; set; }

            /// <summary>Filter by raw merchant ID</summary>
            public int? RawId { get; set; }

            /// <summary>Filter by merchant state</summary>
            public string? State { get; set; }

            /// <summary>Filter by merchant city</summary>
            public string? City { get; set; }
            public IQueryable<Merchant> Apply(IQueryable<Merchant> merchants)
            {
                if (Mcc != null) merchants = merchants.Where(m => m.Mcc == Mcc);
                if (Zip != null) merchants = merchants.Where(m => m.Zip != null && m.Zip == Zip);
                if (RawId != null) merchants = merchants.Where(m => m.RawMerchantId == RawId);
                if (State != null) merchants = merchants.Where(m => m.MerchantState != null && m.MerchantState.ToLower() == State.ToLower());
                if (City != null) merchants = merchants.Where(m => m.MerchantCity != null && m.MerchantCity.ToLower() == City.ToLower());

                return merchants;
            }
        }
    }
}