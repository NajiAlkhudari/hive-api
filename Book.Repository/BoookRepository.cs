using Book.Common.Dtos;
using Book.DB;
using Book.DB.Enums;
using Book.DB.Models;
using Microsoft.EntityFrameworkCore;

namespace Book.Repository;
    public class BoookRepository
{
    private readonly ApplicationDbContext _context;
    public BoookRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Boook>> GetAllBoooksAsync()
    {
        return await _context.Boooks.ToListAsync();
    }

    public async Task<Boook?> GetBoookByIdAsync(Guid id)
    {
        return await _context.Boooks.FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task AddBoookAsync(Boook boook)
    {
        _context.Boooks.Add(boook);
    }

    public async Task UpdateBoookAsync(Boook boook)
    {
        _context.Boooks.Update(boook);
    }

    public async Task DeleteBoookAsync(Guid id)
    {
        var boook = await _context.Boooks.FirstOrDefaultAsync(b => b.Id == id);
        if (boook != null)
        {
            _context.Boooks.Remove(boook);
        }
    }



 public async Task<int> GetApprovedServicesCountAsync()
    {
        return await _context.Services
            .Where(s => s.ServiceStatus == ServiceStatus.Approved)
            .CountAsync();
    }

    public async Task<int> GetActiveVendorsCountAsync()
    {
        return await _context.VendorProfiles
            .Where(v => v.IsActive)
            .CountAsync();
    }

    public async Task<int> GetSuccessfulBookingsCountAsync()
    {
        return await _context.Boooks
            .Where(b => b.Status == BookingStatus.Completed || 
                       b.Status == BookingStatus.Confirmed)
            .CountAsync();
    }

    public async Task<List<ServiceBookingCountDto>> GetBookingsCountPerServiceAsync()
    {
        return await _context.Services
            .Select(s => new ServiceBookingCountDto
            {
                ServiceId = s.Id,
                ServiceTitle = s.Title,
                BookingsCount = s.Bookings.Count,
                SuccessfulBookingsCount = s.Bookings
                    .Count(b => b.Status == BookingStatus.Completed || 
                               b.Status == BookingStatus.Confirmed)
            })
            .ToListAsync();
    }



    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
