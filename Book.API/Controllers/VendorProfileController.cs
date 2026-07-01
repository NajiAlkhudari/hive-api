using Book.Common.Dtos;
using Book.Service.Services;
using Book.Utils;
using Microsoft.AspNetCore.Mvc;
using System; // Required for Guid
using System.Collections.Generic; // Required for List
using System.Threading.Tasks;
using static Book.Service.Services.VendorProfileService; // Required for Task

namespace Book.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VendorProfileController : ControllerBase
{
    private readonly VendorProfileService _service;
    private readonly BookBaseService _bookBaseService; // Following the pattern of UserController

    public VendorProfileController(VendorProfileService service, BookBaseService bookBaseService)
    {
        _service = service;
        _bookBaseService = bookBaseService;
    }

    // [HttpGet]
    // public async Task<HttpResponse<List<VendorProfileDto>>> GetAllVendorProfiles()
    // {
    //     return new HttpResponse<List<VendorProfileDto>>(await _service.GetAllAsync());
    // }

[HttpGet]
public async Task<HttpResponse<PagedResult<VendorProfileDto>>> GetAllVendorProfiles(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10)
{
    var result = await _service.GetAllAsync(pageNumber, pageSize);
    return new HttpResponse<PagedResult<VendorProfileDto>>(result);
}

    [HttpGet("{id}")]
    public async Task<HttpResponse<VendorProfileDto>> GetVendorProfileById(Guid id)
    {
        return new HttpResponse<VendorProfileDto>(await _service.GetById(id));
    }

    [HttpPost]
    public async Task<HttpResponse<VendorProfileDto>> CreateVendorProfile([FromBody] CreateUpdateVendorProfileDto dto)
    {
        return new HttpResponse<VendorProfileDto>(await _service.AddAsync(dto));
    }

    [HttpPut("{id}")]
    public async Task<HttpResponse<VendorProfileDto>> UpdateVendorProfile(Guid id, [FromBody] CreateUpdateVendorProfileDto dto)
    {
        return new HttpResponse<VendorProfileDto>(await _service.UpdateAsync(id, dto));
    }

    [HttpDelete("{id}")]
    public async Task<HttpResponse<Guid>> DeleteVendorProfile(Guid id)
    {
        return new HttpResponse<Guid>(await _service.DeleteAsync(id));
    }
}