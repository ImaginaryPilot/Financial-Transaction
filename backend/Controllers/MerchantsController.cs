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


    [HttpGet]
    public ActionResult<IAsyncEnumerable<ApiModels.Merchant>> GetListAsync(
        [FromQuery] Models.Paging<Merchant> paging, // we support paging
        [FromQuery] RequestModels.Filter filter // we support filtering
    )
    {
        // We check that the queries provided are all valid
        if(!ModelState.IsValid)
            return BadRequest();

        // Apply queries in proper order: filter first, then paging
        // This is important because we want to filter BEFORE limiting results
        var merchants = Models.IApiQuery<Merchant>.ApplyAll(_merchants.SimpleCollection, filter, paging);

        // AsAsyncEnumerable() allows streaming results from DB to client
        // instead of loading everything into memory first
        return Ok(merchants
                    .AsAsyncEnumerable()
                    .Select(ApiModels.Merchant.FromDatabase)
                );
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiModels.Merchant>> GetMerchantAsync(int id) =>
        await _merchants.FindAsync(id) switch
        {
            null => NotFound(),
            var merchant => Ok(ApiModels.Merchant.FromDatabase(merchant))
        };

    // Nested class for request models - keeps related query logic together
    public class RequestModels
    {
        public class Filter : Models.IApiQuery<Merchant>
        {
         public int? Mcc { get; set; }
         public int? Zip { get; set; }
         public int? RawId { get; set; }
         public string? State { get; set; }
         public string? City { get; set; }
            public IQueryable<Merchant> Apply(IQueryable<Merchant> merchants)
            {
                if (Mcc != null) merchants = merchants.Where(m => m.Mcc == Mcc);
                if (Zip != null) merchants = merchants.Where(m => m.Zip != null && m.Zip == Zip);
                if (RawId != null) merchants = merchants.Where(m => m.RawMerchantId == RawId);
                if (State != null) merchants = merchants.Where(m => m.MerchantState != null && m.MerchantState.ToLower() == State.ToLower());
                if (City != null) merchants = merchants.Where(m => m.MerchantCity != null && m.MerchantCity.ToLower().Contains(City.ToLower()));

                return merchants;
            }
        }
    }
}