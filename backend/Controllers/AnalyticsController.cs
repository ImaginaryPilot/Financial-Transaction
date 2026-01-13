using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RUG.WebEng.Group30.Backend.Models;
using RUG.WebEng.Group30.Backend.Repositories;

namespace RUG.WebEng.Group30.Backend.Controllers;

[ApiController]
[Route("[controller]")]
public class AnalyticsController : AbstractController
{
    private readonly TransactionRepository _transactions;

    public AnalyticsController(TransactionRepository transactions)
    {
        _transactions = transactions;
    }

    /// <summary>
    /// Retrieves the average transaction amount per city, grouped by month and year.
    /// </summary>
    /// <remarks>
    /// Results are grouped by city, year, and month, and sorted in ascending order.
    /// For online transactions, set city to "ONLINE".
    /// Filters for year and month are optional.
    /// </remarks>
    [HttpGet("average")]
    [Produces("application/json", "text/csv")]
    [ProducesResponseType(typeof(IEnumerable<ApiModels.AverageAmountResponse>), 200)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    public async Task<IActionResult> GetAverageAmount(
        [FromQuery] RequestModels.AverageFilter filter,
        [FromQuery] Models.ErrorFilter errorFilter
    )
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var transactions = Models.IApiQuery<Transaction>.ApplyAll(_transactions.SimpleCollection, errorFilter, filter);

        var results = await transactions
            .GroupBy(t => new
            {
                City = t.Merchant.MerchantCity,
                Year = t.Date.Year,
                Month = t.Date.Month
            })
            .Select(g => new ApiModels.AverageAmountResponse
            {
                City = g.Key.City,
                Year = g.Key.Year,
                Month = g.Key.Month,
                AverageAmount = Math.Round(g.Average(t => t.Amount), 2)
            })
            .OrderBy(r => r.Year)
            .ThenBy(r => r.Month)
            .ThenBy(r => r.City)
            .ToListAsync();

        return Ok(results);
    }

    /// <summary>
    /// Retrieves the total transaction amount per day for a specific state and calendar month.
    /// </summary>
    /// <remarks>
    /// Results are grouped by state and date, and sorted in ascending order.
    /// Support filtering by year, month, error status, online status and with state being required. 
    /// </remarks>
    [HttpGet("total")]
    [Produces("application/json", "text/csv")]
    [ProducesResponseType(typeof(IEnumerable<ApiModels.TotalAmountResponse>), 200)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    public async Task<IActionResult> GetTotalAmount(
        [FromQuery] RequestModels.TotalFilter filter,
        [FromQuery] Models.Paging<Transaction> paging,
        [FromQuery] Models.ErrorFilter errorFilter,
        [FromQuery] Models.OnlineFilter onlineFilter
    )
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var transactions = Models.IApiQuery<Transaction>.ApplyAll(_transactions.SimpleCollection, errorFilter, onlineFilter, filter);

        var results = await transactions
            .GroupBy(t => new
            {
                State = t.Merchant.MerchantState,
                Date = t.Date.Date
            })
            .Select(g => new ApiModels.TotalAmountResponse
            {
                State = g.Key.State!,
                Date = g.Key.Date,
                TotalAmount = Math.Round(g.Sum(t => t.Amount), 2)
            })
            .OrderBy(r => r.Date)
            .ThenBy(r => r.State)
            .Skip(paging.Offset)
            .Take(paging.Limit)
            .ToListAsync();

        return Ok(results);
    }

    [HttpGet("cities")]
    public async Task<IActionResult> GetCities()
    {
        var cities = await _transactions.SimpleCollection
            .Select(t => t.Merchant.MerchantCity)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();

        return Ok(cities);
    }

    [HttpGet("states")]
    public async Task<IActionResult> GetStates()
    {
        var states = await _transactions.SimpleCollection
            .Select(t => t.Merchant.MerchantState)
            .Distinct()
            .OrderBy(s => s)
            .ToListAsync();

        return Ok(states);
    }

    public class RequestModels
    {
        public class AverageFilter : Models.IApiQuery<Transaction>
        {
            /// <summary> Filter by specific year (1950-2100) </summary>
            [Range(1950, 2100, ErrorMessage = "Year must be between 1950 and 2100")]
            public int? Year { get; set; }

            /// <summary> Filter by month (1-12) </summary>
            [Range(1, 12, ErrorMessage = "Month must be between 1 and 12")]
            public int? Month { get; set; }

            /// <summary> Filter by merchant city name, for online transactions, use "ONLINE" </summary>
            [Required(AllowEmptyStrings = false, ErrorMessage = "City cannot be empty")]
            public string? City { get; set; }

            public IQueryable<Transaction> Apply(IQueryable<Transaction> transactions)
            {
                if (Year != null) transactions = transactions.Where(t => t.Date.Year == Year);
                if (Month != null) transactions = transactions.Where(t => t.Date.Month == Month);
                if (!string.IsNullOrEmpty(City)) transactions = transactions.Where(t => t.Merchant.MerchantCity == City);

                return transactions;
            }
        }

        public class TotalFilter : Models.IApiQuery<Transaction>
        {
            /// <summary> Filter by specific year (1950-2100) </summary>
            [Range(1950, 2100, ErrorMessage = "Year must be between 1950 and 2100")]
            public int? Year { get; set; }

            /// <summary> Filter by month (1-12) </summary>
            [Range(1, 12, ErrorMessage = "Month must be between 1 and 12")]
            public int? Month { get; set; }

            /// <summary> Filter by state name </summary>
            [Required(AllowEmptyStrings = false, ErrorMessage = "State cannot be empty")]
            public string? State { get; set; }

            public IQueryable<Transaction> Apply(IQueryable<Transaction> transactions)
            {
                if (Year != null) transactions = transactions.Where(t => t.Date.Year == Year);
                if (Month != null) transactions = transactions.Where(t => t.Date.Month == Month);
                if (!string.IsNullOrEmpty(State)) transactions = transactions.Where(t => t.Merchant.MerchantState == State);

                return transactions;
            }
        }
    }
}