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

    [HttpGet("{id}", Name="GetTransactionById")]
    public async Task<ActionResult<ApiModels.Transaction>> GetTransactionAsync(int id)
    {
        var transaction = await _transactions.FindAsync(id);
        if (transaction == null)
            return NotFound();
        return Ok(ApiModels.Transaction.FromDatabase(transaction));
    }

    [HttpPost]
    public async Task<ActionResult<ApiModels.Transaction>> CreateTransactionAsync([FromBody] ApiModels.Transaction transactionModel)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var transaction = transactionModel.ToDatabase();
        await _transactions.CreateAsync(transaction);

        // Returns 201 Created with URL to the new transaction
        return CreatedAtRoute(
            "GetTransactionById", 
            new { id = transaction.Id }, 
            ApiModels.Transaction.FromDatabase(transaction)
        );
    }
}