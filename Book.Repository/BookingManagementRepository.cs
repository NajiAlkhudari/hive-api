// Book.Repository/BookingManagementRepository.cs
using Book.DB;
using Book.DB.Enums;
using Book.DB.Models;
using Microsoft.EntityFrameworkCore;

namespace Book.Repository;

public class BookingManagementRepository
{
    private readonly ApplicationDbContext _context;

    public BookingManagementRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Boook>>GetVendorBookingsAsync(Guid vendorId, BookingStatus? status, DateTime? fromDate, DateTime? toDate)
    {
        var query = _context.Boooks
            .Include(b => b.Client)
            .Include(b => b.Service)
                .ThenInclude(s => s.VendorProfile)
            .Where(b => b.Service.VendorProfileId == vendorId);

        // فلترة حسب الحالة
        if (status.HasValue)
        {
            query = query.Where(b => b.Status == status.Value);
        }

        // فلترة حسب التاريخ
        if (fromDate.HasValue)
        {
            query = query.Where(b => b.BookingDate >= fromDate.Value.Date);
        }

        if (toDate.HasValue)
        {
            query = query.Where(b => b.BookingDate <= toDate.Value.Date);
        }

        return await query
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    // جلب طلبات الحجز المعلقة (Pending)
    public async Task<List<Boook>> GetPendingBookingsAsync(Guid vendorId)
    {
        return await _context.Boooks
            .Include(b => b.Client)
            .Include(b => b.Service)
                .ThenInclude(s => s.VendorProfile)
            .Where(b => b.Service.VendorProfileId == vendorId &&
                       b.Status == BookingStatus.Pending)
            .OrderBy(b => b.BookingDate)
            .ThenBy(b => b.StartTime)
            .ToListAsync();
    }


    public async Task<List<Boook>> GetConfirmedBookingsAsync(Guid vendorId)
    {
        return await _context.Boooks
            .Include(b => b.Client)
            .Include(b => b.Service)
                .ThenInclude(s => s.VendorProfile)
            .Where(b => b.Service.VendorProfileId == vendorId &&
                       b.Status == BookingStatus.Confirmed)
            .OrderBy(b => b.BookingDate)
            .ThenBy(b => b.StartTime)
            .ToListAsync();
    }
    



     public async Task<List<Boook>> GetCompleteBookingsAsync(Guid vendorId)
    {
        return await _context.Boooks
            .Include(b => b.Client)
            .Include(b => b.Service)
                .ThenInclude(s => s.VendorProfile)
            .Where(b => b.Service.VendorProfileId == vendorId &&
                       b.Status == BookingStatus.Completed)
            .OrderBy(b => b.BookingDate)
            .ThenBy(b => b.StartTime)
            .ToListAsync();
    }


   public async Task<List<Boook>> GetCanceldBookingsAsync(Guid vendorId)
    {
        return await _context.Boooks
            .Include(b => b.Client)
            .Include(b => b.Service)
                .ThenInclude(s => s.VendorProfile)
            .Where(b => b.Service.VendorProfileId == vendorId &&
                       b.Status == BookingStatus.Cancelled)
            .OrderBy(b => b.BookingDate)
            .ThenBy(b => b.StartTime)
            .ToListAsync();
    }


    // جلب حجز واحد مع التفاصيل
    public async Task<Boook?> GetBookingByIdAsync(Guid bookingId)
    {
        return await _context.Boooks
            .Include(b => b.Client)
            .Include(b => b.Service)
                .ThenInclude(s => s.VendorProfile)
            .FirstOrDefaultAsync(b => b.Id == bookingId);
    }

    // تحديث حالة الحجز
    public async Task<bool> UpdateBookingStatusAsync(Guid bookingId, BookingStatus newStatus)
    {
        var booking = await _context.Boooks.FirstOrDefaultAsync(b => b.Id == bookingId);
        
        if (booking == null)
            return false;

        booking.Status = newStatus;
        
        await _context.SaveChangesAsync();
        return true;
    }

    // التحقق من تعارض الحجز مع حجوزات أخرى مؤكدة
    public async Task<bool> HasConflictingBookingsAsync(Guid serviceId, DateTime bookingDate, TimeSpan startTime, TimeSpan endTime, Guid? excludeBookingId = null)
    {
        var query = _context.Boooks
            .Where(b => b.ServiceId == serviceId &&
                       b.BookingDate.Date == bookingDate.Date &&
                       b.Status == BookingStatus.Confirmed);

        if (excludeBookingId.HasValue)
        {
            query = query.Where(b => b.Id != excludeBookingId.Value);
        }

        var conflictingBookings = await query.ToListAsync();

        foreach (var booking in conflictingBookings)
        {
            // تحويل الأوقات
            TimeSpan bookingStartTime;
            TimeSpan bookingEndTime;

            if (booking.StartTime is TimeSpan ts1)
                bookingStartTime = ts1;
            else
                bookingStartTime = TimeSpan.Parse(booking.StartTime.ToString());

            if (booking.EndTime is TimeSpan ts2)
                bookingEndTime = ts2;
            else
                bookingEndTime = TimeSpan.Parse(booking.EndTime.ToString());

            // التحقق من التداخل
            if (startTime < bookingEndTime && endTime > bookingStartTime)
            {
                return true; // يوجد تعارض
            }
        }

        return false; // لا يوجد تعارض
    }
}
