using Book.Common.Dtos;
using Book.Service.Services;
using Book.Utils;
using Microsoft.AspNetCore.Mvc;
using System; // Required for Guid
using System.Collections.Generic; // Required for List
using System.Threading.Tasks; // Required for Task

namespace Book.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientController : ControllerBase
{
    private readonly ClientService _service;
    private readonly BookBaseService _bookBaseService; 

    public ClientController(ClientService service, BookBaseService bookBaseService)
    {
        _service = service;
        _bookBaseService = bookBaseService;
    }

    [HttpGet]
    public async Task<HttpResponse<List<ClientDto>>> GetAllClients()
    {
        return new HttpResponse<List<ClientDto>>(await _service.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<HttpResponse<ClientDto>> GetClientById(Guid id)
    {
        return new HttpResponse<ClientDto>(await _service.GetById(id));
    }

    [HttpPost]
    public async Task<HttpResponse<ClientDto>> CreateClient([FromBody] CreateUpdateClientDto dto)
    {
        return new HttpResponse<ClientDto>(await _service.AddAsync(dto));
    }

    [HttpPut("{id}")]
    public async Task<HttpResponse<ClientDto>> UpdateClient(Guid id, [FromBody] CreateUpdateClientDto dto)
    {
        return new HttpResponse<ClientDto>(await _service.UpdateAsync(id, dto));
    }

    [HttpDelete("{id}")]
    public async Task<HttpResponse<Guid>> DeleteClient(Guid id)
    {
        return new HttpResponse<Guid>(await _service.DeleteAsync(id));
    }
}