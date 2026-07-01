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
public class RatingController : ControllerBase
{
    private readonly RatingService _service;
    private readonly BookBaseService _bookBaseService;

    public RatingController(RatingService service, BookBaseService bookBaseService)
    {
        _service = service;
        _bookBaseService = bookBaseService;
    }

    [HttpGet]
    public async Task<HttpResponse<List<RatingDto>>> GetAllRatings()
    {
        return new HttpResponse<List<RatingDto>>(await _service.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<HttpResponse<RatingDto>> GetRatingById(Guid id)
    {
        return new HttpResponse<RatingDto>(await _service.GetById(id));
    }

    [HttpPost]
    public async Task<HttpResponse<RatingDto>> CreateRating([FromBody] CreateUpdateRatingDto dto)
    {
        return new HttpResponse<RatingDto>(await _service.AddAsync(dto));
    }

    [HttpPut("{id}")]
    public async Task<HttpResponse<RatingDto>> UpdateRating(Guid id, [FromBody] CreateUpdateRatingDto dto)
    {
        return new HttpResponse<RatingDto>(await _service.UpdateAsync(id, dto));
    }

    [HttpDelete("{id}")]
    public async Task<HttpResponse<Guid>> DeleteRating(Guid id)
    {
        return new HttpResponse<Guid>(await _service.DeleteAsync(id));
    }
}