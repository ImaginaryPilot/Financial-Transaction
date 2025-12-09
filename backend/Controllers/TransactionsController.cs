using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RUG.WebEng.Group30.Backend.Models;
using RUG.WebEng.Group30.Backend.Repositories;

namespace RUG.WebEng.Group30.Backend.Controllers;

[ApiController]
[Route("[controller]")]
public class TransactionsController : AbstractController
{
    private readonly TransactionRepository _transactions;

    public TransactionsController(TransactionRepository transactions)
    {
        _transactions = transactions;
    }


    [HttpGet]
    public ActionResult<IAsyncEnumerable<ApiModels.Transaction>> GetListAsync(
        [FromQuery] Models.Paging<Transaction> paging // we support just paging
    )
    {
        // We check that the query provided is valid
        if(!ModelState.IsValid)
            return BadRequest();

        var transactions = _transactions.SimpleCollection;
        transactions = paging.Apply(transactions);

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
        return Ok(transactions
                    .AsAsyncEnumerable()
                    .Select(ApiModels.Transaction.FromDatabase)
                );
    }
}