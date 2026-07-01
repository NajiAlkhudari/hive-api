
using Book.DB.Enums;

namespace Book.Common.Dtos;

public class UpdateBookingStatusDto
    {
        public Guid BookingId { get; set; }
        public BookingStatus NewStatus { get; set; }
        public string? ReasonForCancellation { get; set; } // في حال الرفض
    }