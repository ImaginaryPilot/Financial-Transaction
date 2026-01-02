using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using RUG.WebEng.Group30.Backend.Models;

// Base controller providing shared functionality for all API controllers
// Includes common request model definitions and query interfaces;
public abstract class AbstractController : ControllerBase
{
    public class Models
    {
        public interface IApiQuery<T>
        {
            public IQueryable<T> Apply(IQueryable<T> items);

            // Function to apply some collection of queries in order.
            public static IQueryable<T> ApplyAll(IQueryable<T> items, params IApiQuery<T>[] queries) =>
                queries.Aggregate(items, (items, query) => query.Apply(items));
        }

        // This is a query implementation supporting paging
        public class Paging<T> : IApiQuery<T>
        {
            /// <summary>Number of items to return (1-100)</summary>
            [BindRequired]
            [Range(1, 100)]
            public int Limit { get; set; }
            
            /// <summary>Number of items to skip (0 or higher), default is 0</summary>
            [Range(0, int.MaxValue)]
            public int Offset { get; set; } = 0;

            public IQueryable<T> Apply(IQueryable<T> items) => items.Skip(Offset).Take(Limit);
        }

         public class ErrorFilter : IApiQuery<Transaction>
        {
            /// <summary>Filter by error status: true = only errors, false = only no errors, null = include both</summary>
            public bool? HasErrors { get; set; }

            public IQueryable<Transaction> Apply(IQueryable<Transaction> transactions)
            {
                if (HasErrors != null)
                {
                    if (HasErrors.Value)
                        transactions = transactions.Where(t => t.Errors != null && t.Errors != "");
                    else
                        transactions = transactions.Where(t => t.Errors == null || t.Errors == "");
                }
                return transactions;
            }
        }

        public class OnlineFilter : IApiQuery<Transaction>
        {
            /// <summary>Filter by online status: true = only online, false = only non-online, null = include both</summary>
            public bool? IsOnline { get; set; }

            public IQueryable<Transaction> Apply(IQueryable<Transaction> transactions)
            {
                if (IsOnline.HasValue)
                {
                    if (IsOnline.Value)
                        transactions = transactions.Where(t => t.UseChip == "Online Transaction");
                    else
                        transactions = transactions.Where(t => t.UseChip != "Online Transaction");
                }
                return transactions;
            }
        }
    }
}