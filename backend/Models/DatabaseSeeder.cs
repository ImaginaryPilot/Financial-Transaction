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
        var raw = s.Trim().Replace("$", "").Replace(",", "");
        return decimal.Parse(raw, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
    }

    public static async Task InitializeAsync(DatabaseContext context)
    {
        // Ensure database exists
        await context.Database.EnsureCreatedAsync();

        // Already seeded?
        if (await context.Transactions.AnyAsync())
            return;

        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            IgnoreBlankLines = true,
            TrimOptions = TrimOptions.Trim,
            PrepareHeaderForMatch = args => args.Header.Replace("_", "").ToLower()
        };

        // Load existing merchants (no tracking)
        var existingMerchants = await context.Merchants.AsNoTracking().ToListAsync();
        var merchantLookup = existingMerchants
            .ToDictionary(m => (m.RawMerchantId, m.MerchantCity, m.MerchantState ?? string.Empty, m.Zip ?? string.Empty, m.Mcc), m => m);

        // Batch settings
        const int transactionBatchSize = 500;  // Reduced from 5000 to avoid deadlocks
        var transactionBatch = new List<Transaction>(transactionBatchSize);

        using var reader = new StreamReader("../dataset/transactions_data.csv");
        using var csv = new CsvReader(reader, config);

        int transactionCount = 0;
        int merchantCount = 0;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        Console.WriteLine("Starting database seeding...");

        await foreach (var r in csv.GetRecordsAsync<CSVTransaction>())
        {
            // Filter years
            if (r.Date.Year != 2010 && r.Date.Year != 2011 && r.Date.Year != 2012)
                continue;

            // Merchant lookup or create new
            if (!merchantLookup.TryGetValue((r.MerchantId, r.MerchantCity, r.MerchantState ?? string.Empty, r.Zip ?? string.Empty, r.Mcc), out var merchant))
            {
                merchant = new Merchant
                {
                    RawMerchantId = r.MerchantId,
                    MerchantCity = r.MerchantCity,
                    MerchantState = string.IsNullOrWhiteSpace(r.MerchantState) ? null : r.MerchantState,
                    Zip = string.IsNullOrWhiteSpace(r.Zip) ? null : r.Zip,
                    Mcc = r.Mcc
                };

                merchantLookup[(r.MerchantId, r.MerchantCity, r.MerchantState ?? string.Empty, r.Zip ?? string.Empty, r.Mcc)] = merchant;
                merchantCount++;
            }

            // Create transaction
            var transaction = new Transaction
            {
                Id = r.Id,
                Date = r.Date,
                ClientId = r.ClientId,
                CardId = r.CardId,
                Amount = ParseAmount(r.Amount),
                UseChip = r.UseChip,
                Errors = string.IsNullOrWhiteSpace(r.Errors) ? null : r.Errors,
                Merchant = merchant
            };

            transactionBatch.Add(transaction);
            transactionCount++;

            // Save batch
            if (transactionBatch.Count >= transactionBatchSize)
            {
                Console.WriteLine($"[{sw.Elapsed:hh\\:mm\\:ss}] Saving batch of {transactionBatch.Count} transactions... (Total: {transactionCount} trans, {merchantCount} merchants)");
                await SaveTransactionBatch(context, transactionBatch);
                transactionBatch.Clear();
            }
        }

        // Save any remaining transactions
        if (transactionBatch.Count > 0)
        {
            Console.WriteLine($"[{sw.Elapsed:hh\\:mm\\:ss}] Saving final batch of {transactionBatch.Count} transactions...");
            await SaveTransactionBatch(context, transactionBatch);
            transactionBatch.Clear();
        }

        sw.Stop();
        Console.WriteLine($"[{sw.Elapsed:hh\\:mm\\:ss}] Seeding complete! Total: {transactionCount} transactions, {merchantCount} new merchants.");
    }

    private static async Task SaveTransactionBatch(DatabaseContext context, List<Transaction> batch)
    {
        await context.Transactions.AddRangeAsync(batch);
        await context.SaveChangesAsync();

        // Detach to free memory
        foreach (var t in batch)
            context.Entry(t).State = EntityState.Detached;
    }
}
