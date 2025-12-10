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

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiModels.Transaction>> UpdateTransactionAsync(int id, [FromBody] ApiModels.Transaction transactionModel)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var existingTransaction = await _transactions.FindAsync(id);
        if (existingTransaction == null)
            return NotFound();
        
        existingTransaction.Date = transactionModel.Date;
        existingTransaction.ClientId = transactionModel.ClientId;
        existingTransaction.CardId = transactionModel.CardId;
        existingTransaction.Amount = transactionModel.Amount;
        existingTransaction.UseChip = transactionModel.UseChip;
        existingTransaction.Errors = transactionModel.Errors;

        if (transactionModel.Merchant != null)
        {
            existingTransaction.Merchant.RawMerchantId = transactionModel.Merchant.RawMerchantId;
            existingTransaction.Merchant.MerchantCity = transactionModel.Merchant.MerchantCity;
            existingTransaction.Merchant.MerchantState = transactionModel.Merchant.MerchantState;
            existingTransaction.Merchant.Zip = transactionModel.Merchant.Zip;
            existingTransaction.Merchant.Mcc = transactionModel.Merchant.Mcc;
        }

        await _transactions.UpdateAsync(existingTransaction);

        return Ok(ApiModels.Transaction.FromDatabase(existingTransaction));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiModels.Transaction>> DeleteTransactionAsync(int id)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var existingTransaction = await _transactions.FindAsync(id);
        if(existingTransaction == null)
            return NotFound();

        await _transactions.DeleteAsync(existingTransaction);

        return NoContent();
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