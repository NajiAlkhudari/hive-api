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
public class BookController : ControllerBase
{
    private readonly BookService _service; // Based on your 'BookService' class
    private readonly BookBaseService _bookBaseService;

    public BookController(BookService service, BookBaseService bookBaseService)
    {
        _service = service;
        _bookBaseService = bookBaseService;
    }

    [HttpGet]
    public async Task<HttpResponse<List<BookDto>>> GetAllBooks()
    {
        return new HttpResponse<List<BookDto>>(await _service.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<HttpResponse<BookDto>> GetBookById(Guid id)
    {
        return new HttpResponse<BookDto>(await _service.GetById(id));
    }

[HttpPost]
public async Task<HttpResponse<BookDto>> CreateBook([FromBody] CreateUpdateBookDto dto)
{
    var book = await _service.AddAsync(dto, dto.ClientPhoneNumber, dto.ClientName);
    return new HttpResponse<BookDto>(book);
}
    [HttpPut("{id}")]
    public async Task<HttpResponse<BookDto>> UpdateBook(Guid id, [FromBody] CreateUpdateBookDto dto)
    {
        return new HttpResponse<BookDto>(await _service.UpdateAsync(id, dto));
    }

    [HttpDelete("{id}")]
    public async Task<HttpResponse<Guid>> DeleteBook(Guid id)
    {
        return new HttpResponse<Guid>(await _service.DeleteAsync(id));
    }
}