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
public class StatisticsController : ControllerBase
{
    private readonly BookService _service;

    public StatisticsController(BookService service)
    {
        _service = service;
    }
 [HttpGet("approved-services-count")]
    public async Task<HttpResponse<int>> GetApprovedServicesCount()
    {
        var count = await _service.GetApprovedServicesCountAsync();
        return new HttpResponse<int>(count);
    }

    // 2- عدد مقدمي الخدمات
    [HttpGet("vendors-count")]
    public async Task<HttpResponse<int>> GetVendorsCount()
    {
        var count = await _service.GetActiveVendorsCountAsync();
        return new HttpResponse<int>(count);
    }

    // 3- عدد الحجوزات الناجحة
    [HttpGet("successful-bookings-count")]
    public async Task<HttpResponse<int>> GetSuccessfulBookingsCount()
    {
        var count = await _service.GetSuccessfulBookingsCountAsync();
        return new HttpResponse<int>(count);
    }

    // 4- عدد حجوزات كل خدمة
    [HttpGet("bookings-per-service")]
    public async Task<HttpResponse<List<ServiceBookingCountDto>>> GetBookingsPerService()
    {
        var result = await _service.GetBookingsCountPerServiceAsync();
        return new HttpResponse<List<ServiceBookingCountDto>>(result);
    }

    // API إضافي: جميع الإحصائيات مرة واحدة
    [HttpGet("dashboard")]
    public async Task<HttpResponse<StatisticsDto>> GetDashboardStatistics()
    {
        var stats = await _service.GetStatisticsAsync();
        return new HttpResponse<StatisticsDto>(stats);
    }
}
