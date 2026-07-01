using Book.Common.Dtos;
using Book.Service.Services;
using Book.Utils;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Book.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AvailabilityController : ControllerBase
    {
        private readonly AvailabilityService _service;

        public AvailabilityController(AvailabilityService service)
        {
            _service = service;
        }

        [HttpPost("available-slots")]
        public async Task<HttpResponse<List<AvailableSlotDto>>> GetAvailableSlots([FromBody] GetAvailableSlotsDto dto)
        {
            var slots = await _service.GetAvailableSlotsAsync(dto);
            return new HttpResponse<List<AvailableSlotDto>>(slots);
        }
    }
}