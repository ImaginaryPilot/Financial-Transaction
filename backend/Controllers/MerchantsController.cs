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

        var merchant = _merchants.SimpleCollection;
        merchant = paging.Apply(merchant);

        // Here we do some async magic.
        // Typically, you would asynchronously get all results from the database,
        // then convert them, and then return them to the framework, so this function
        // would itself be async.
        //
        // However, since C#9, we have support for async enumerables. That means that
        // we can take the DB query and convert it into an async enumerable, which
        // in practice allows us to start processing the entities while new results
        // are coming in, in sort-of a stream/pipeline fashion! We pass this list
        // to the framework and it will incrementally wait for the next item to arrive
        // before converting it.
        return Ok(merchant
                    .AsAsyncEnumerable()
                    .Select(ApiModels.Merchant.FromDatabase)
                );
    }
}