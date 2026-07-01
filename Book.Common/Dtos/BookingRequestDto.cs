using Book.DB.Enums;

namespace Book.Common.Dtos;


 public class BookingRequestDto
    {
        public Guid Id { get; set; }
        public Guid ServiceId { get; set; }
        public string ServiceName { get; set; }
        public Guid ClientId { get; set; }
        public string ClientName { get; set; }
        public string ClientPhone { get; set; }
        public DateTime BookingDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public BookingStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
