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
        [FromQuery] Models.Paging<Merchant> paging // we support just paging
    )
    {
        // We check that the query provided is valid
        if(!ModelState.IsValid)
            return BadRequest();

        var merchants = _merchants.SimpleCollection;
        merchants = paging.Apply(merchants);

        // before converting it.
        return Ok(merchants
                    .AsAsyncEnumerable()
                    .Select(ApiModels.Merchant.FromDatabase)
                );
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiModels.Merchant>> GetMerchantByRawIdAsync(int id)
    {
        var merchant = await _merchants.FindByRawIdAsync(id);
        if (merchant == null)
            return NotFound();
        return Ok(ApiModels.Merchant.FromDatabase(merchant));
    }
}