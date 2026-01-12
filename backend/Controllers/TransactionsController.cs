using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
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
    private readonly MerchantRepository _merchants;

    public TransactionsController(
        TransactionRepository transactions,
        MerchantRepository merchants
    )
    {
        _transactions = transactions;
        _merchants = merchants;
    }

    /// <summary>
    /// Retrieves a list of transactions with optional filtering, ordering, and pagination.
    /// </summary>
    /// <remarks>
    /// Supports filtering by client ID, year, month, day, city, card ID, merchant ID, error status, and online status.
    /// Results can be ordered by Date, Amount, ClientId, CardId, or MerchantId in ascending or descending order.
    /// Year and PreviousYears parameters are mutually exclusive.
    /// </remarks>
    [HttpGet]
    [Produces("application/json", "text/csv")]
    [ProducesResponseType(typeof(IAsyncEnumerable<ApiModels.Transaction>), 200)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    public async Task<ActionResult<IAsyncEnumerable<ApiModels.Transaction>>> GetListAsync(
        [FromQuery] Models.Paging<Transaction> paging,
        [FromQuery] RequestModels.TransactionsFilter filter,
        [FromQuery] RequestModels.TransactionsOrder order,
        [FromQuery] Models.ErrorFilter errorFilter,
        [FromQuery] Models.OnlineFilter onlineFilter
    )
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // year and previous years are mutually exclusive
        if (filter.Year.HasValue && filter.PreviousYears.HasValue)
        {
            ModelState.AddModelError("Year", "Year and PreviousYears parameters are mutually exclusive");
            return ValidationProblem(ModelState);
        }

        var transactions = Models.IApiQuery<Transaction>.ApplyAll(_transactions.SimpleCollection, errorFilter, onlineFilter, filter, order, paging);

        return Ok(transactions
                    .AsAsyncEnumerable()
                    .Select(ApiModels.Transaction.FromDatabase)
                );
    }

    /// <summary>
    /// Creates a new transaction.
    /// </summary>
    /// <remarks>
    /// Merchant information is required. If a merchant with the same RawMerchantId, City, State, Zip, and MCC exists, it will be reused. 
    /// Otherwise, a new merchant will be created.
    /// UseChip field indicates the type of transaction: "Swipe Transaction" or "Online Transaction".
    /// Online transactions (UseChip = "Online Transaction") must have merchant city set to "ONLINE".
    /// </remarks>
    [HttpPost]
    [Produces("application/json", "text/csv")]
    [ProducesResponseType(typeof(ApiModels.Transaction), 201)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    public async Task<ActionResult<ApiModels.Transaction>> CreateTransactionAsync([FromBody] ApiModels.Transaction transactionModel)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Merchant info is required
        if (transactionModel.Merchant == null)
        {
            ModelState.AddModelError("Merchant", "Merchant information is required");
            return ValidationProblem(ModelState);
        }

        // Find or create new merchant
        // A unique merchant is: RawMerchantId + City + State + Zip + MCC
        var merchant = await _merchants.SimpleCollection
            .FirstOrDefaultAsync(m =>
                m.RawMerchantId == transactionModel.Merchant.RawMerchantId &&
                m.MerchantCity == transactionModel.Merchant.MerchantCity &&
                m.MerchantState == transactionModel.Merchant.MerchantState &&
                m.Zip == transactionModel.Merchant.Zip &&
                m.Mcc == transactionModel.Merchant.Mcc
            );

        if (merchant == null)
        {
            merchant = new Merchant
            {
                RawMerchantId = transactionModel.Merchant.RawMerchantId,
                MerchantCity = transactionModel.Merchant.MerchantCity,
                MerchantState = transactionModel.Merchant.MerchantState,
                Zip = transactionModel.Merchant.Zip,
                Mcc = transactionModel.Merchant.Mcc
            };
            await _merchants.CreateAsync(merchant);
        }

        var transaction = new Transaction
        {
            Date = transactionModel.Date,
            ClientId = transactionModel.ClientId,
            CardId = transactionModel.CardId,
            Amount = transactionModel.Amount,
            UseChip = transactionModel.UseChip,
            Errors = transactionModel.Errors,
            MerchantId = merchant.Id,
            Merchant = merchant
        };

        await _transactions.CreateAsync(transaction);

        return CreatedAtRoute(
            "GetTransactionById",
            new { id = transaction.Id },
            ApiModels.Transaction.FromDatabase(transaction)
        );
    }

    /// <summary>
    /// Deletes all transactions for a specific client, optionally filtered by year and month.
    /// </summary>
    /// <remarks>
    /// ClientId is required. Year and Month are optional filters.
    /// Returns the number of deleted transactions.
    /// </remarks>
    [HttpDelete]
    [Produces("application/json", "text/csv")]
    [ProducesResponseType(typeof(ApiModels.DeleteCountResponse), 200)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    public async Task<ActionResult> DeleteTransactionsBulkAsync([FromQuery] RequestModels.TransactionsBulkDeleteFilter filter)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var query = Models.IApiQuery<Transaction>.ApplyAll(_transactions.SimpleCollection, filter);

        var count = await query.ExecuteDeleteAsync();
        return Ok(new ApiModels.DeleteCountResponse { DeletedCount = count });

    }

    /// <summary>
    /// Retrieves a single transaction by its ID.
    /// </summary>
    /// <param name="id">The transaction ID</param>
    [HttpGet("{id}", Name = "GetTransactionById")]
    [Produces("application/json", "text/csv")]
    [ProducesResponseType(typeof(ApiModels.Transaction), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<ActionResult<ApiModels.Transaction>> GetTransactionAsync(int id) =>
        await _transactions.FindAsync(id) switch
        {
            null => NotFound(),
            var transaction => Ok(ApiModels.Transaction.FromDatabase(transaction))
        };

    /// <summary>
    /// Updates an existing transaction by ID.
    /// </summary>
    /// <param name="id">The transaction ID</param>
    /// <param name="updateModel">The updated transaction data (merchant cannot be changed)</param>
    /// <remarks>
    /// The merchant associated with a transaction cannot be modified after creation.
    /// </remarks>
    [HttpPut("{id}")]
    [Produces("application/json", "text/csv")]
    [ProducesResponseType(typeof(ApiModels.Transaction), 200)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<ActionResult<ApiModels.Transaction>> UpdateTransactionAsync(int id, [FromBody] ApiModels.TransactionUpdate updateModel)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Find existing transaction
        var existingTransaction = await _transactions.FindAsync(id);
        if (existingTransaction == null)
            return NotFound();

        // Update transaction fields, merchant cannot be changed
        existingTransaction.Date = updateModel.Date;
        existingTransaction.ClientId = updateModel.ClientId;
        existingTransaction.CardId = updateModel.CardId;
        existingTransaction.Amount = updateModel.Amount;
        existingTransaction.UseChip = updateModel.UseChip;
        existingTransaction.Errors = updateModel.Errors;

        var newMerchant = await _merchants.FindAsync(updateModel.MerchantId);
        if(newMerchant == null)
        {
            ModelState.AddModelError("Merchant Id", $"Merchant with ID {updateModel.MerchantId} does not exist");
            return ValidationProblem(ModelState);
        }

        if(updateModel.UseChip == "Online Transaction" && newMerchant.MerchantCity.ToUpper() != "ONLINE" || 
           updateModel.UseChip == "Swipe Transaction" && newMerchant.MerchantCity.ToUpper() == "ONLINE")
        {
            ModelState.AddModelError("UseChip", $"UseChip '{updateModel.UseChip}' is incompatible with merchant city '{newMerchant.MerchantCity}'");
            return ValidationProblem(ModelState);
        }
        existingTransaction.MerchantId = newMerchant.Id;
        existingTransaction.Merchant = newMerchant;

        await _transactions.UpdateAsync(existingTransaction);

        return Ok(ApiModels.Transaction.FromDatabase(existingTransaction));
    }

    /// <summary>
    /// Deletes a single transaction by its ID.
    /// </summary>
    /// <param name="id">The transaction ID</param>
    [HttpDelete("{id}")]
    [Produces("application/json", "text/csv")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<ActionResult> DeleteTransactionAsync(int id) =>
        await _transactions.FindAsync(id) switch
        {
            null => NotFound(),
            var transaction => await _transactions.DeleteAsync(transaction).ContinueWith(_ => NoContent())
        };

    // Nested class for request models - keeps related query logic together
    public class RequestModels
    {
        public class TransactionsFilter : Models.IApiQuery<Transaction>
        {
            /// <summary>Filter by client ID</summary>
            [Range(0, int.MaxValue, ErrorMessage = "ClientId must be a positive number")]
            public int? ClientId { get; set; }

            /// <summary>Filter by specific year (1950-2100)</summary>
            [Range(1950, 2100, ErrorMessage = "Year must be between 1950 and 2100")]
            public int? Year { get; set; }

            /// <summary>Filter by previous M years from current year (mutually exclusive with Year)</summary>
            [Range(1, 100, ErrorMessage = "PreviousYears must be between 1 and 100")]
            public int? PreviousYears { get; set; }

            /// <summary>Filter by month (1-12)</summary>
            [Range(1, 12, ErrorMessage = "Month must be between 1 and 12")]
            public int? Month { get; set; }

            /// <summary>Filter by day of month (1-31)</summary>
            [Range(1, 31, ErrorMessage = "Day must be between 1 and 31")]
            public int? Day { get; set; }

            /// <summary>Filter by merchant city name</summary>
            public string? City { get; set; }

            /// <summary>Filter by card ID</summary>
            [Range(0, int.MaxValue, ErrorMessage = "CardId must be a positive number")]
            public int? CardId { get; set; }

            /// <summary>Filter by merchant ID</summary>
            [Range(0, int.MaxValue, ErrorMessage = "MerchantId must be a positive number")]
            public int? MerchantId { get; set; }

            public IQueryable<Transaction> Apply(IQueryable<Transaction> transactions)
            {
                if (ClientId != null) transactions = transactions.Where(t => t.ClientId == ClientId);

                if (Year.HasValue)
                {
                    transactions = transactions.Where(t => t.Date.Year == Year.Value);
                }

                if (PreviousYears.HasValue)
                {
                    var currentYear = DateTime.Now.Year;
                    var startYear = currentYear - PreviousYears.Value;
                    transactions = transactions.Where(t => t.Date.Year > startYear && t.Date.Year <= currentYear);
                }

                if (Month != null) transactions = transactions.Where(t => t.Date.Month == Month);
                if (Day != null) transactions = transactions.Where(t => t.Date.Day == Day);
                if (!string.IsNullOrEmpty(City)) transactions = transactions.Where(t => t.Merchant.MerchantCity.ToLower() == City.ToLower());
                if (CardId != null) transactions = transactions.Where(t => t.CardId == CardId);
                if (MerchantId != null) transactions = transactions.Where(t => t.MerchantId == MerchantId);
                return transactions;
            }
        }

        public class TransactionsOrder : Models.IApiQuery<Transaction>
        {
            [BindProperty(Name = "order-by")]
            public Column? By { get; set; }

            [BindProperty(Name = "order-dir")]
            public Dir? Direction { get; set; } = Dir.Asc;

            public enum Dir { Asc, Desc }
            public enum Column { Date, Amount, ClientId, CardId, MerchantId }

            public IQueryable<Transaction> Apply(IQueryable<Transaction> transactions) =>
                (By, Direction) switch
                {
                    (Column.Date, Dir.Asc) => transactions.OrderBy(t => t.Date),
                    (Column.Date, Dir.Desc) => transactions.OrderByDescending(t => t.Date),
                    (Column.Amount, Dir.Asc) => transactions.OrderBy(t => t.Amount),
                    (Column.Amount, Dir.Desc) => transactions.OrderByDescending(t => t.Amount),
                    (Column.ClientId, Dir.Asc) => transactions.OrderBy(t => t.ClientId),
                    (Column.ClientId, Dir.Desc) => transactions.OrderByDescending(t => t.ClientId),
                    (Column.CardId, Dir.Asc) => transactions.OrderBy(t => t.CardId),
                    (Column.CardId, Dir.Desc) => transactions.OrderByDescending(t => t.CardId),
                    (Column.MerchantId, Dir.Asc) => transactions.OrderBy(t => t.MerchantId),
                    (Column.MerchantId, Dir.Desc) => transactions.OrderByDescending(t => t.MerchantId),
                    _ => transactions, // No ordering if not specified
                };
        }

        public class TransactionsBulkDeleteFilter : Models.IApiQuery<Transaction>
        {
            /// <summary>Filter by client ID (required)</summary>
            [Required]
            [Range(0, int.MaxValue, ErrorMessage = "ClientId must be a positive number")]
            public int? ClientId { get; set; }

            /// <summary>Filter by specific year (1950-2100)</summary>
            [Range(1950, 2100, ErrorMessage = "Year must be between 1950 and 2100")]
            public int? Year { get; set; }

            /// <summary>Filter by month (1-12)</summary>
            [Range(1, 12, ErrorMessage = "Month must be between 1 and 12")]
            public int? Month { get; set; }

            public IQueryable<Transaction> Apply(IQueryable<Transaction> transactions)
            {
                if (ClientId != null) transactions = transactions.Where(t => t.ClientId == ClientId.Value);
                if (Year != null) transactions = transactions.Where(t => t.Date.Year == Year.Value);
                if (Month != null) transactions = transactions.Where(t => t.Date.Month == Month.Value);
                return transactions;
            }
        }
    }
}