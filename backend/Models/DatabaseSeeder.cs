using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;

namespace RUG.WebEng.Group30.Backend.Models;

// This class is just written to import the movie data from the json file
// into the database. It first parses the JSON into a list of objects (of
// type JsonMovieModel) and then adds each of these items to the Database.
// It is painfully slow.
public class DatabaseSeeder
{
    private static decimal ParseAmount(string s)
    {
        string raw = s.Trim();
        raw = raw.Replace("$", "").Replace(",", "");
        decimal value = decimal.Parse(raw);
        return value;
    }

    public static async Task InitializeAsync(DatabaseContext context)
    {
        await context.Database.EnsureCreatedAsync();

        // Check whether there are already any movies in the database
        if (await context.Transactions.AnyAsync())
        {
            return;
        }

        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            IgnoreBlankLines = true,
            TrimOptions = TrimOptions.Trim,
            PrepareHeaderForMatch = args => args.Header.Replace("_", "").ToLower()
        };

        // Otherwise, open data file
        using var reader = new StreamReader("../dataset/transactions_data.csv");
        using var csv = new CsvReader(reader, config);
        
        var records = csv.GetRecords<CSVTransaction>()
                         .Where(r => r.Date.Year == 2010 || r.Date.Year == 2011 || r.Date.Year == 2012) // <-- filter 3 years
                         .ToList();

        foreach (var r in records)
        {
            var transaction = new Transaction
            {
                Id = r.Id,
                Date = r.Date,
                ClientId = r.ClientId,
                CardId = r.CardId,
                Amount = ParseAmount(r.Amount),
                UseChip = r.UseChip
            };

            context.Transactions.Add(transaction);
        }

        await context.SaveChangesAsync();
    }
}
