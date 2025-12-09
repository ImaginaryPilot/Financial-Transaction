using Microsoft.EntityFrameworkCore;
using RUG.WebEng.Group30Project.Backend;

namespace RUG.WebEng.Group30Project.Backend.Repositories;

public class TransactionRepository(DatabaseContext context) : IRepository<Transaction, int>
{
    protected DatabaseContext _context = context;
    
    public IQueryable<Transaction> SimpleCollection => _context.Transactions;

    public async Task<bool> CreateAsync(Trasaction trasaction)
    {
        // Check whether name already exists
        // if(await _context.Transaction.AnyAsync(a => a.Name == trasaction.Name))
        //     return false;

        // Otherwise, create new entry
        _context.Transactions.Add(trasaction);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task DeleteAsync(Transaction transaction)
    {
        _context.Transactions.Remove(transaction);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(Transaction transaction)
    {
        _context.Update(transaction); // This call will make sure the provided actor
                                // is "known" by EF
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Transaction?> FindAsync(int id) => await FullCollection.FirstOrDefaultAsync(t => t.Id == id);
}
