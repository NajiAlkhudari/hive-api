using Book.Common.Dtos;
using Book.Common.Exceptions;
using Book.Service.Services;
using Book.Utils;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Book.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServiceAvailabilityController : ControllerBase
{
    private readonly ServiceAvailabilityService _service;
    private readonly BookBaseService _bookBaseService;

    public ServiceAvailabilityController(ServiceAvailabilityService service, BookBaseService bookBaseService)
    {
        _service = service;
        _bookBaseService = bookBaseService;
    }

    [HttpGet]
    public async Task<HttpResponse<List<ServiceAvailabilityDto>>> GetAllServiceAvailabilities()
    {
        return new HttpResponse<List<ServiceAvailabilityDto>>(await _service.GetAllAsync());
    }
    [HttpGet("service/{serviceId}")]
public async Task<HttpResponse<List<ServiceAvailabilityDto>>> GetServiceAvailabilitiesByServiceId(Guid serviceId)
{
    return new HttpResponse<List<ServiceAvailabilityDto>>(
        await _service.GetByServiceIdAsync(serviceId)
    );
}

    [HttpGet("{id}")]
    public async Task<HttpResponse<ServiceAvailabilityDto>> GetServiceAvailabilityById(Guid id)
    {
        return new HttpResponse<ServiceAvailabilityDto>(await _service.GetById(id));
    }

    // [HttpPost]
    // public async Task<HttpResponse<ServiceAvailabilityDto>> CreateServiceAvailability([FromBody] CreateUpdateServiceAvailabilityDto dto)
    // {
    //     return new HttpResponse<ServiceAvailabilityDto>(await _service.AddAsync(dto));
    // }
    // ServiceAvailabilityController.cs
[HttpPost]
public async Task<IActionResult> CreateServiceAvailability([FromBody] CreateUpdateServiceAvailabilityDto dto)
{
    try
    {
        var result = await _service.AddAsync(dto);
        return Ok(new HttpResponse<ServiceAvailabilityDto>(result));
    }
    catch (BaseException ex)
    {
        return StatusCode(ex.StatusCode, new 
        { 
            success = false, 
            message = ex.Message 
        });
    }
    catch (Exception ex)
    {
        return StatusCode(500, new 
        { 
            success = false, 
            message = "An error occurred while adding availability" 
        });
    }
}

    [HttpPut("{id}")]
    public async Task<HttpResponse<ServiceAvailabilityDto>> UpdateServiceAvailability(Guid id, [FromBody] CreateUpdateServiceAvailabilityDto dto)
    {
        return new HttpResponse<ServiceAvailabilityDto>(await _service.UpdateAsync(id, dto));
    }

    [HttpDelete("{id}")]
    public async Task<HttpResponse<Guid>> DeleteServiceAvailability(Guid id)
    {
        return new HttpResponse<Guid>(await _service.DeleteAsync(id));
    }
}