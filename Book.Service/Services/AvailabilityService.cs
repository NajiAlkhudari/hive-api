using Book.Common.Dtos;
using Book.DB.Models;
using Book.Repository;

namespace Book.Service.Services
{
    public class AvailabilityService
    {
        private readonly AvailabilityRepository _repository;

        public AvailabilityService(AvailabilityRepository repository)
        {
            _repository = repository;
        }


        

        public async Task<List<AvailableSlotDto>> GetAvailableSlotsAsync(GetAvailableSlotsDto dto)
        {
            var service = await _repository.GetServiceWithAvailabilityAsync(dto.ServiceId);

            if (service == null)
                return new List<AvailableSlotDto>();

            var serviceDuration = TimeSpan.FromMinutes(service.durationInMinutes);
            var blockedSlots = await _repository.GetBlockedSlotsAsync(service.VendorProfileId, dto.FromDate, dto.ToDate);
            var activeBookings = await _repository.GetActiveBookingsAsync(dto.ServiceId, dto.FromDate, dto.ToDate);

            var availableSlots = new List<AvailableSlotDto>();

            for (var date = dto.FromDate.Date; date <= dto.ToDate.Date; date = date.AddDays(1))
            {
                var dayOfWeek = date.DayOfWeek;
                var dayAvailabilities = service.ServiceAvailabilities
                    .Where(sa => sa.DayOfWeek == dayOfWeek);

                foreach (var sa in dayAvailabilities)
                {
                    var slotStart = date + sa.StartTime;
                    var slotEnd = date + sa.EndTime;

                    while (slotStart + serviceDuration <= slotEnd)
                    {
                        var singleSlotEnd = slotStart + serviceDuration;

                        // تجاهل المواعيد في الماضي
                        if (singleSlotEnd <= DateTime.Now)
                        {
                            slotStart = singleSlotEnd;
                            continue;
                        }

                        // تحقق من المواعيد المحظورة
                        bool isBlocked = blockedSlots.Any(b =>
                            b.StartDateTime < singleSlotEnd && b.EndDateTime > slotStart);

                        // تحقق من الحجوزات النشطة
                        bool isBooked = false;
                        foreach (var booking in activeBookings)
                        {
                            // تحقق من نفس اليوم
                            if (booking.BookingDate.Date == date.Date)
                            {
                                TimeSpan bookingStartTime;
                                TimeSpan bookingEndTime;

                                // تحويل StartTime إلى TimeSpan
                                if (booking.StartTime is TimeSpan)
                                    bookingStartTime = (TimeSpan)booking.StartTime;
                                else
                                    bookingStartTime = TimeSpan.Parse(booking.StartTime.ToString());

                                // تحويل EndTime إلى TimeSpan
                                if (booking.EndTime is TimeSpan)
                                    bookingEndTime = (TimeSpan)booking.EndTime;
                                else
                                    bookingEndTime = TimeSpan.Parse(booking.EndTime.ToString());

                                var bookingStart = date + bookingStartTime;
                                var bookingEnd = date + bookingEndTime;

                                // إذا كان هناك تداخل
                                if (bookingStart < singleSlotEnd && bookingEnd > slotStart)
                                {
                                    isBooked = true;
                                    break;
                                }
                            }
                        }

                        if (!isBlocked && !isBooked)
                        {
                            availableSlots.Add(new AvailableSlotDto
                            {
                              Start = DateTime.SpecifyKind(slotStart, DateTimeKind.Unspecified),
                              End = DateTime.SpecifyKind(singleSlotEnd, DateTimeKind.Unspecified)
                            });
                        }

                        slotStart = singleSlotEnd;
                    }
                }
            }

            return availableSlots.OrderBy(s => s.Start).ToList();
        }
    
    
    
    
    
    
    }
    



}