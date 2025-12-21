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

    // GET /analytics/average
    [HttpGet("average")]
    public async Task<IActionResult> GetAverageAmount(
        [FromQuery] RequestModels.AverageFilter filter,
        [FromQuery] Models.ErrorFilter errorFilter
    )
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var transactions = Models.IApiQuery<Transaction>.ApplyAll(_transactions.SimpleCollection, errorFilter, filter);

        var results = await transactions
            .GroupBy(t => new
            {
                City = t.Merchant.MerchantCity,
                Year = t.Date.Year,
                Month = t.Date.Month
            })
            .Select(g => new
            {
                city = g.Key.City,
                year = g.Key.Year,
                month = g.Key.Month,
                average_amount = Math.Round(g.Average(t => t.Amount), 2)
            })
            .OrderBy(r => r.year)
            .ThenBy(r => r.month)
            .ThenBy(r => r.city)
            .ToListAsync();

        return Ok(results);
    }

    // GET /analytics/total
    [HttpGet("total")]
    public async Task<IActionResult> GetTotalAmount(
        [FromQuery] RequestModels.TotalFilter filter,
        [FromQuery] Models.Paging<Transaction> paging,
        [FromQuery] Models.ErrorFilter errorFilter,
        [FromQuery] Models.OnlineFilter onlineFilter
    )
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var transactions = Models.IApiQuery<Transaction>.ApplyAll(_transactions.SimpleCollection, errorFilter, onlineFilter, filter);

        var results = await transactions
            .GroupBy(t => new
            {
                State = t.Merchant.MerchantState,
                Date = t.Date.Date
            })
            .Select(g => new
            {
                state = g.Key.State,
                date = g.Key.Date,
                total_amount = Math.Round(g.Sum(t => t.Amount), 2)
            })
            .OrderBy(r => r.date)
            .ThenBy(r => r.state)
            .Skip(paging.Offset)
            .Take(paging.Limit)
            .ToListAsync();

        return Ok(results);
    }

    // Nested class for request models - keeps related query logic together
    public class RequestModels
    {
        // Filter for /analytics/average endpoint
        public class AverageFilter : Models.IApiQuery<Transaction>
        {
            // Year should be reasonable
            [Range(1950, 2100, ErrorMessage = "Year must be between 1950 and 2100")]
            public int? Year { get; set; }

            // Month must be 1-12
            [Range(1, 12, ErrorMessage = "Month must be between 1 and 12")]
            public int? Month { get; set; }

            // City name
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

        // Filter for /analytics/total endpoint
        public class TotalFilter : Models.IApiQuery<Transaction>
        {
            // Year should be reasonable
            [Range(1950, 2100, ErrorMessage = "Year must be between 1950 and 2100")]
            public int? Year { get; set; }

            // Month must be 1-12
            [Range(1, 12, ErrorMessage = "Month must be between 1 and 12")]
            public int? Month { get; set; }

            // State name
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