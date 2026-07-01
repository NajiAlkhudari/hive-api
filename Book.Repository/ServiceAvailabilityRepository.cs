using Book.DB;
using Book.DB.Models;
using Microsoft.EntityFrameworkCore;

namespace Book.Repository;

public class serviceAvailabilityRepository
{
    private readonly ApplicationDbContext _context;
    public serviceAvailabilityRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ServiceAvailability>> GetAllServiceAvailabilitiesAsync()
    {
        return await _context.ServiceAvailabilities.ToListAsync();
    }

    public async Task<List<ServiceAvailability>> GetServiceAvailabilitiesByServiceIdAsync(Guid serviceId)
{
    return await _context.ServiceAvailabilities
        .Where(sa => sa.ServiceId == serviceId)
        .OrderBy(sa => sa.DayOfWeek)
        .ThenBy(sa => sa.StartTime)
        .ToListAsync();
}
    public async Task<ServiceAvailability?> GetServiceAvailabilityByIdAsync(Guid id)
    {
        return await _context.ServiceAvailabilities.FirstOrDefaultAsync(sa => sa.Id == id);
    }

    public async Task AddServiceAvailabilityAsync(ServiceAvailability serviceAvailability)
    {
        _context.ServiceAvailabilities.Add(serviceAvailability);
    }

    public async Task UpdateServiceAvailabilityAsync(ServiceAvailability serviceAvailability)

    {
        _context.ServiceAvailabilities.Update(serviceAvailability);
    }
    public async Task DeleteServiceAvailabilityAsync(Guid id)
    {
        var serviceAvailability = await _context.ServiceAvailabilities.FirstOrDefaultAsync(sa => sa.Id == id);
        if (serviceAvailability != null)
        {
            _context.ServiceAvailabilities.Remove(serviceAvailability);
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

}
