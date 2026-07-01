using Book.Common.Dtos;
using Book.Service.Services;
using Book.Utils;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Book.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BlockedSlotsController : ControllerBase
{
    private readonly BlockedSlotsService _service;
    private readonly BookBaseService _bookBaseService;

    public BlockedSlotsController(BlockedSlotsService service, BookBaseService bookBaseService)
    {
        _service = service;
        _bookBaseService = bookBaseService;
    }

    [HttpGet]
    public async Task<HttpResponse<List<BlockedSlotsDto>>> GetAllBlockedSlots()
    {
        return new HttpResponse<List<BlockedSlotsDto>>(await _service.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<HttpResponse<BlockedSlotsDto>> GetBlockedSlotsById(Guid id)
    {
        return new HttpResponse<BlockedSlotsDto>(await _service.GetById(id));
    }

    [HttpPost]
    public async Task<HttpResponse<BlockedSlotsDto>> CreateBlockedSlots([FromBody] CreateUpdateBlockedSlotsDto dto)
    {
        return new HttpResponse<BlockedSlotsDto>(await _service.AddAsync(dto));
    }

    [HttpPut("{id}")]
    public async Task<HttpResponse<BlockedSlotsDto>> UpdateBlockedSlots(Guid id, [FromBody] CreateUpdateBlockedSlotsDto dto)
    {
        return new HttpResponse<BlockedSlotsDto>(await _service.UpdateAsync(id, dto));
    }

    [HttpDelete("{id}")]
    public async Task<HttpResponse<Guid>> DeleteBlockedSlots(Guid id)
    {
        return new HttpResponse<Guid>(await _service.DeleteAsync(id));
    }

    [HttpGet("vendor/{vendorProfileId}")]
public async Task<HttpResponse<List<BlockedSlotsDto>>> GetBlockedSlotsByVendor(Guid vendorProfileId)
{
    return new HttpResponse<List<BlockedSlotsDto>>(
        await _service.GetByVendorIdAsync(vendorProfileId)
    );
}
}