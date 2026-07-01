using Book.DB.Enums;

namespace Book.Common.Dtos;


public class GetBookingRequestsDto
    {
        public Guid VendorId { get; set; }
        public BookingStatus? Status { get; set; } // null = جميع الحالات
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }