// DTOs/ServiceBookingCountDto.cs
namespace Book.Common.Dtos;

    public class ServiceBookingCountDto
    {
        public Guid ServiceId { get; set; }
        public string ServiceTitle { get; set; }
        public int BookingsCount { get; set; }
        public int SuccessfulBookingsCount { get; set; }
    }

    public class StatisticsDto
    {
        public int ApprovedServicesCount { get; set; }
        public int ActiveVendorsCount { get; set; }
        public int SuccessfulBookingsCount { get; set; }
    }
