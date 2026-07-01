using Book.Common.Dtos;
using Book.Service.Services;
using Book.Utils;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static Book.Service.Services.ServiceService;

namespace Book.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServiceController : ControllerBase
{
    private readonly ServiceService _service;
    private readonly BookBaseService _bookBaseService;

    public ServiceController(ServiceService service, BookBaseService bookBaseService)
    {
        _service = service;
        _bookBaseService = bookBaseService;
    }

[HttpGet]
public async Task<HttpResponse<PagedResult<ServiceDto>>> GetAllServices(
    int pageNumber = 1, 
    int pageSize = 10)
{
    var result = await _service.GetAllAsync(pageNumber, pageSize);
    return new HttpResponse<PagedResult<ServiceDto>>(result);
}


[HttpGet("pending")]
public async Task<HttpResponse<PagedResult<ServiceDto>>> GetAllPendingServices(
    int pageNumber = 1, 
    int pageSize = 10)
{
    var result = await _service.GetAllPendingAsync(pageNumber, pageSize);
    return new HttpResponse<PagedResult<ServiceDto>>(result);
}


[HttpGet("approved")]
public async Task<HttpResponse<PagedResult<ServiceDto>>> GetAllApprovedServices(
    int pageNumber = 1,
    int pageSize = 10,
    [FromQuery] string? serviceName = null)
{
    var result = await _service.GetAllApprovedAsync(pageNumber, pageSize, serviceName);
    return new HttpResponse<PagedResult<ServiceDto>>(result);
}


[HttpGet("rejected")]
public async Task<HttpResponse<PagedResult<ServiceDto>>> GetAllRejectedServices(
    int pageNumber = 1, 
    int pageSize = 10)
{
    var result = await _service.GetAllRejectedAsync(pageNumber, pageSize);
    return new HttpResponse<PagedResult<ServiceDto>>(result);
}

    [HttpPost("{serviceId}/approve")]
public async Task<HttpResponse<ServiceDto>> ApproveService(Guid serviceId)
{
    var approvedService = await _service.ApproveServiceAsync(serviceId);
    return new HttpResponse<ServiceDto>(approvedService);
}


[HttpPost("{serviceId}/reject")]
public async Task<HttpResponse<ServiceDto>> RejectService(Guid serviceId)
{
    var approvedService = await _service.RejectedServiceAsync(serviceId);
    return new HttpResponse<ServiceDto>(approvedService);
}




[HttpGet("vendor/{vendorId}/approved")]
public async Task<HttpResponse<List<ServiceDto>>> GetApprovedServicesByVendor(Guid vendorId)
{
    var services = await _service.GetApprovedServicesByVendorAsync(vendorId);
    return new HttpResponse<List<ServiceDto>>(services);
}



[HttpGet("vendor/{vendorId}/pending")]
public async Task<HttpResponse<List<ServiceDto>>> GetPendingServicesByVendor(Guid vendorId)
{
    var services = await _service.GetPendingServicesByVendorAsync(vendorId);
    return new HttpResponse<List<ServiceDto>>(services);
}




[HttpGet("vendor/{vendorId}/rejected")]
public async Task<HttpResponse<List<ServiceDto>>> GetRejectedServicesByVendor(Guid vendorId)
{
    var services = await _service.GetRejectedServicesByVendorAsync(vendorId);
    return new HttpResponse<List<ServiceDto>>(services);
}

[HttpGet("vendor/{vendorId}/all")]
public async Task<HttpResponse<List<ServiceDto>>> GetServicesByVendor(Guid vendorId)
{
    var services = await _service.GetServicesByVendorAsync(vendorId);
    return new HttpResponse<List<ServiceDto>>(services);
}


    [HttpGet("{id}")]
    public async Task<HttpResponse<ServiceDto>> GetServiceById(Guid id)
    {
        return new HttpResponse<ServiceDto>(await _service.GetById(id));
    }

    // [HttpPost]
    // public async Task<HttpResponse<ServiceDto>> CreateService([FromBody] CreateUpdateServiceDto dto)
    // {
    //     return new HttpResponse<ServiceDto>(await _service.AddAsync(dto));
    // }

    [HttpPost]
public async Task<HttpResponse<ServiceDto>> CreateService([FromForm] CreateUpdateServiceDto form)
{
    var dto = new CreateUpdateServiceDto
    {
        Title = form.Title,
        Description = form.Description,
        Info = form.Info,
        Price = form.Price,
        DurationInMinutes = form.DurationInMinutes,
        VendorProfileId = form.VendorProfileId,
        ServiceStatus = form.ServiceStatus,
    };

    var result = await _service.AddAsync(dto);

    if (form.ImageFile != null)
    {
        var image = await _service.UploadServiceImageAsync(result.Id, form.ImageFile, HttpContext);
        result.ImagePath = image;
    }

    return new HttpResponse<ServiceDto>(result);
}


    [HttpPut("{id}")]
    public async Task<HttpResponse<ServiceDto>> UpdateService(Guid id, [FromBody] CreateUpdateServiceDto dto)
    {
        return new HttpResponse<ServiceDto>(await _service.UpdateAsync(id, dto));
    }

    [HttpDelete("{id}")]
    public async Task<HttpResponse<Guid>> DeleteService(Guid id)
    {
        return new HttpResponse<Guid>(await _service.DeleteAsync(id));
    }

    // [HttpPost("upload-image/{id}")]
    // public async Task<HttpResponse<string>> UploadServiceImage(Guid id, IFormFile file)
    // {
    //     var imagePath = await _service.UploadServiceImageAsync(id, file, HttpContext);
    //     return new HttpResponse<string>(imagePath);
    // }
//     [HttpPost("upload-image/{id}")]
// public async Task<HttpResponse<string>> UploadServiceImage(Guid id, [FromForm] IFormFile file)
// {
//     var imagePath = await _service.UploadServiceImageAsync(id, file, HttpContext);
//     return new HttpResponse<string>(imagePath);
// }
[HttpGet("search-approved")]
public async Task<HttpResponse<List<ServiceDto>>> SearchApprovedServices(
    [FromQuery] string? serviceName,
    [FromQuery] string? approverName)
{
    var result = await _service.SearchApprovedServicesAsync(serviceName ?? string.Empty, approverName ?? string.Empty);
    return new HttpResponse<List<ServiceDto>>(result);
}
}