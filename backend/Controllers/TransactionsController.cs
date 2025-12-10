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
        [FromQuery] Models.Paging<Transaction> paging
    )
    {
        if(!ModelState.IsValid)
            return BadRequest();

        var transactions = _transactions.SimpleCollection;
        transactions = paging.Apply(transactions);

        return Ok(transactions
                    .AsAsyncEnumerable()
                    .Select(ApiModels.Transaction.FromDatabase)
                );
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiModels.Transaction>> GetActorAsync(int id) =>
        await _transactions.FindAsync(id) switch
        {
            null => NotFound(),
            var transaction => Ok(ApiModels.Transaction.FromDatabase(transaction))
        };
}