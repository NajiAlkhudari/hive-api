// Book.Service/Services/BookingManagementService.cs
using Book.Common.Dtos;
using Book.DB.Enums;
using Book.DB.Models;
using Book.Repository;

namespace Book.Service.Services
{
    public class BookingManagementService
    {
        private readonly BookingManagementRepository _repository;
        private readonly WhatsAppService _whatsAppService;

        public BookingManagementService(
            BookingManagementRepository repository,
            WhatsAppService whatsAppService)
        {
            _repository = repository;
            _whatsAppService = whatsAppService;
        }

        // جلب جميع طلبات الحجز للبائع
        public async Task<List<BookingRequestDto>> GetVendorBookingsAsync(GetBookingRequestsDto dto)
        {
            var bookings = await _repository.GetVendorBookingsAsync(
                dto.VendorId,
                dto.Status,
                dto.FromDate,
                dto.ToDate
            );
            return bookings.Select(b => MapToDto(b)).ToList();
        }

        // جلب طلبات الحجز المعلقة فقط
        public async Task<List<BookingRequestDto>> GetPendingBookingsAsync(Guid vendorId)
        {
            var bookings = await _repository.GetPendingBookingsAsync(vendorId);
            return bookings.Select(b => MapToDto(b)).ToList();
        }

        // الموافقة على الحجز ✅ هون التعديل
        public async Task<(bool Success, string Message)> ConfirmBookingAsync(Guid bookingId)
        {
            var booking = await _repository.GetBookingByIdAsync(bookingId);

            if (booking == null)
                return (false, "الحجز غير موجود");

            if (booking.Status != BookingStatus.Pending)
                return (false, "لا يمكن تأكيد هذا الحجز لأنه ليس في حالة انتظار");

            // التحقق من عدم وجود تعارض
            TimeSpan startTime = booking.StartTime is TimeSpan ts1 ? ts1 : TimeSpan.Parse(booking.StartTime.ToString());
            TimeSpan endTime   = booking.EndTime   is TimeSpan ts2 ? ts2 : TimeSpan.Parse(booking.EndTime.ToString());

            bool hasConflict = await _repository.HasConflictingBookingsAsync(
                booking.ServiceId,
                booking.BookingDate,
                startTime,
                endTime,
                booking.Id
            );

            if (hasConflict)
                return (false, "يوجد تعارض مع حجز آخر مؤكد في نفس الوقت");

            // تحديث الحالة إلى Confirmed
            bool updated = await _repository.UpdateBookingStatusAsync(bookingId, BookingStatus.Confirmed);

            if (!updated)
                return (false, "فشل تحديث حالة الحجز");

            // ✅ إرسال إشعار واتساب للعميل بعد التأكيد
            var clientPhone = booking.Client?.PhoneNumber;
            var clientName  = booking.Client?.Name ?? "Guest";

            if (!string.IsNullOrEmpty(clientPhone))
            {
                await _whatsAppService.SendBookingConfirmationAsync(
                    phoneNumber : clientPhone,
                    clientName  : clientName,
                    bookingDate : booking.BookingDate,
                    startTime   : startTime,
                    endTime     : endTime,
                    bookingId   : booking.Id,
                    status      : "Confirmed"
                );
            }

            return (true, "تم تأكيد الحجز بنجاح");
        }

        // رفض الحجز
        public async Task<(bool Success, string Message)> RejectBookingAsync(Guid bookingId, string? reason = null)
        {
            var booking = await _repository.GetBookingByIdAsync(bookingId);

            if (booking == null)
                return (false, "الحجز غير موجود");

            if (booking.Status != BookingStatus.Pending)
                return (false, "لا يمكن رفض هذا الحجز لأنه ليس في حالة انتظار");

            bool updated = await _repository.UpdateBookingStatusAsync(bookingId, BookingStatus.Cancelled);

            if (updated)
                return (true, "تم رفض الحجز بنجاح");
            else
                return (false, "فشل تحديث حالة الحجز");
        }

        // إلغاء حجز مؤكد
        public async Task<(bool Success, string Message)> CancelConfirmedBookingAsync(Guid bookingId, string? reason = null)
        {
            var booking = await _repository.GetBookingByIdAsync(bookingId);

            if (booking == null)
                return (false, "الحجز غير موجود");

            if (booking.Status != BookingStatus.Confirmed)
                return (false, "لا يمكن إلغاء هذا الحجز لأنه ليس مؤكداً");

            var bookingDateTime = booking.BookingDate.Date +
                (booking.StartTime is TimeSpan ts ? ts : TimeSpan.Parse(booking.StartTime.ToString()));

            if (bookingDateTime <= DateTime.Now)
                return (false, "لا يمكن إلغاء حجز قد بدأ أو انتهى");

            bool updated = await _repository.UpdateBookingStatusAsync(bookingId, BookingStatus.Cancelled);

            if (updated)
                return (true, "تم إلغاء الحجز بنجاح");
            else
                return (false, "فشل تحديث حالة الحجز");
        }

        // تحويل النموذج إلى DTO
        private BookingRequestDto MapToDto(Boook booking)
        {
            TimeSpan startTime = booking.StartTime is TimeSpan ts1 ? ts1 : TimeSpan.Parse(booking.StartTime.ToString());
            TimeSpan endTime   = booking.EndTime   is TimeSpan ts2 ? ts2 : TimeSpan.Parse(booking.EndTime.ToString());

            return new BookingRequestDto
            {
                Id          = booking.Id,
                ServiceId   = booking.ServiceId,
                ServiceName = booking.Service?.Title ?? "",
                ClientId    = booking.ClientId,
                ClientName  = booking.Client?.Name ?? "",
                ClientPhone = booking.Client?.PhoneNumber ?? "",
                BookingDate = booking.BookingDate,
                StartTime   = startTime,
                EndTime     = endTime,
                Status      = booking.Status,
                CreatedAt   = booking.CreatedAt
            };
        }
    }
}