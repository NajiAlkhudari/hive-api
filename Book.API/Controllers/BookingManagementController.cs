// Book.API/Controllers/BookingManagementController.cs
using Book.Common.Dtos;
using Book.Service.Services;
using Book.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Book.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingManagementController : ControllerBase
    {
        private readonly BookingManagementService _service;

        public BookingManagementController(BookingManagementService service)
        {
            _service = service;
        }

        // جلب جميع طلبات الحجز للبائع
        [HttpPost("vendor-bookings")]
        public async Task<HttpResponse<List<BookingRequestDto>>> GetVendorBookings([FromBody] GetBookingRequestsDto dto)
        {
            var bookings = await _service.GetVendorBookingsAsync(dto);
            return new HttpResponse<List<BookingRequestDto>>(bookings);
        }

        // جلب طلبات الحجز المعلقة فقط
        [HttpGet("pending/{vendorId}")]
        public async Task<HttpResponse<List<BookingRequestDto>>> GetPendingBookings(Guid vendorId)
        {
            var bookings = await _service.GetPendingBookingsAsync(vendorId);
            return new HttpResponse<List<BookingRequestDto>>(bookings);
        }

        // الموافقة على الحجز
        [HttpPost("confirm/{bookingId}")]
        public async Task<ActionResult<HttpResponse<string>>> ConfirmBooking(Guid bookingId)
        {
            var result = await _service.ConfirmBookingAsync(bookingId);
            
            if (result.Success)
            {
                return Ok(new HttpResponse<string>(result.Message));
            }
            else
            {
                return BadRequest(result.Message);
            }
        }

        // رفض الحجز
        [HttpPost("reject/{bookingId}")]
        public async Task<ActionResult<HttpResponse<string>>> RejectBooking(Guid bookingId, [FromBody] string? reason = null)
        {
            var result = await _service.RejectBookingAsync(bookingId, reason);
            
            if (result.Success)
            {
                return Ok(new HttpResponse<string>(result.Message));
            }
            else
            {
                return BadRequest(result.Message);
            }
        }

        // إلغاء حجز مؤكد
        [HttpPost("cancel/{bookingId}")]
        public async Task<ActionResult<HttpResponse<string>>> CancelBooking(Guid bookingId, [FromBody] string? reason = null)
        {
            var result = await _service.CancelConfirmedBookingAsync(bookingId, reason);
            
            if (result.Success)
            {
                return Ok(new HttpResponse<string>(result.Message));
            }
            else
            {
                return BadRequest(result.Message);
            }
        }
    }
}