using Book.DB;
using Book.DB.Enums;
using Book.DB.Models;
using Microsoft.EntityFrameworkCore;

namespace Book.Repository;

public class AvailabilityRepository
{
    private readonly ApplicationDbContext _context;

    public AvailabilityRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Service?> GetServiceWithAvailabilityAsync(Guid serviceId)
    {
        return await _context.Services
            .Include(s => s.ServiceAvailabilities)
            .Include(s => s.VendorProfile)
            .FirstOrDefaultAsync(s => s.Id == serviceId);
    }

    public async Task<List<BlockedSlots>> GetBlockedSlotsAsync(Guid vendorId, DateTime from, DateTime to)
    {
        return await _context.BlockedSlots
            .Where(b => b.VendorProfileId == vendorId &&
                       b.StartDateTime <= to &&
                       b.EndDateTime >= from)
            .ToListAsync();
    }

public async Task<List<Boook>> GetActiveBookingsAsync(Guid serviceId, DateTime from, DateTime to)
{
    return await _context.Boooks
        .Where(b => b.ServiceId == serviceId &&
                    b.BookingDate.Date >= from.Date &&
                    b.BookingDate.Date <= to.Date &&
                    (b.Status == BookingStatus.Pending || 
                     b.Status == BookingStatus.Confirmed))   
        .ToListAsync();
}

}