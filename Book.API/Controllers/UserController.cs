using Book.Common.Dtos;
using Book.Service.Services;
using Book.Utils;
using Microsoft.AspNetCore.Mvc;

namespace Book.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly UserService _service;
    private readonly BookBaseService _bookBaseService;

    public UserController(UserService service, BookBaseService bookBaseService)
    {
        _service = service;
        _bookBaseService = bookBaseService;
    }

    [HttpGet]
    public async Task<HttpResponse<List<UserDto>>> GetAllUsers()
    {
        return new HttpResponse<List<UserDto>>(await _service.GetAllAsync());
    }

    [HttpGet("{id}")]

    public async Task<HttpResponse<UserDto>> GetUserById(Guid id)
    {
        return new HttpResponse<UserDto>(await _service.GetById(id));
    }

    [HttpPost]
    public async Task<HttpResponse<UserDto>> CreateUser([FromBody] CreateUpdateUserDto dto)
    {
        return new HttpResponse<UserDto>(await _service.AddAsync(dto));
    }

    [HttpPut("{id}")]
    public async Task<HttpResponse<UserDto>> UpdateUser(Guid id, [FromBody] CreateUpdateUserDto dto)
    {
        return new HttpResponse<UserDto>(await _service.UpdateAsync(id, dto));
    }

    [HttpDelete("{id}")]
    public async Task<HttpResponse<Guid>> DeleteUser(Guid id)
    {
        return new HttpResponse<Guid>(await _service.DeleteAsync(id));
    }

    [HttpPost("upload-image/{id}")]
    public async Task<HttpResponse<string>> UploadProfileImage(Guid id, IFormFile file)
    {
        var imagePath = await _service.UploadProfileImageAsync(id, file, HttpContext);
        return new HttpResponse<string>(imagePath);
    }


}