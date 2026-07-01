using Book.DB;
using Book.DB.Models;
using Microsoft.EntityFrameworkCore;

namespace Book.Repository;

public class BlockedSlotsRepository
{
    private readonly ApplicationDbContext _context;
    public BlockedSlotsRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<BlockedSlots>> GetAllBlockedSlotsAsync()
    {
        return await _context.BlockedSlots.ToListAsync();
    }

// BlockedSlotsRepository.cs - أضف هذا
public async Task<List<BlockedSlots>> GetBlockedSlotsByVendorIdAsync(Guid vendorProfileId)
{
    return await _context.BlockedSlots
        .Where(bs => bs.VendorProfileId == vendorProfileId)
        .OrderByDescending(bs => bs.StartDateTime)
        .ToListAsync();
}
    public async Task<BlockedSlots?> GetBlockedSlotsByIdAsync(Guid id)
    {
        return await _context.BlockedSlots.FirstOrDefaultAsync(bs => bs.Id == id);
    }

    public async Task AddBlockedSlotsAsync(BlockedSlots blockedSlots)
    {
        _context.BlockedSlots.Add(blockedSlots);
    }

    public async Task UpdateBlockedSlotsAsync(BlockedSlots blockedSlots)
    {
        _context.BlockedSlots.Update(blockedSlots);
    }

    public async Task DeleteBlockedSlotsAsync(Guid id)
    {
        var blockedSlots = await _context.BlockedSlots.FirstOrDefaultAsync(bs => bs.Id == id);
        if (blockedSlots != null)
        {
            _context.BlockedSlots.Remove(blockedSlots);
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

}
