using Microsoft.EntityFrameworkCore;
using RUG.WebEng.Group30.Backend.Models;

namespace RUG.WebEng.Group30.Backend.Repositories;

public class MerchantRepository(DatabaseContext context) : IRepository<Merchant, int>
{
    protected DatabaseContext _context = context;
    
    public IQueryable<Merchant> SimpleCollection => _context.Merchants;

    public async Task<bool> CreateAsync(Merchant merchant)
    {
        // Check whether name already exists
        if(await _context.Merchants.AnyAsync(m => m.RawMerchantId == merchant.RawMerchantId))
            return false;

        // Otherwise, create new entry
        _context.Merchants.Add(merchant);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task DeleteAsync(Merchant merchant)
    {
        _context.Merchants.Remove(merchant);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(Merchant merchant)
    {
        _context.Update(merchant); // This call will make sure the provided actor
                                // is "known" by EF
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Merchant?> FindAsync(int id) => await SimpleCollection.FirstOrDefaultAsync(m => m.Id == id);

    public async Task<Merchant?> FindByRawIdAsync(int rawMerchantId) =>
    await SimpleCollection.FirstOrDefaultAsync(m => m.RawMerchantId == rawMerchantId);

}
