namespace Book.Common.Dtos;
   

    public class GetAvailableSlotsDto
    {
        public Guid ServiceId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
