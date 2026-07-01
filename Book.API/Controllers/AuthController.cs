using System.Security.Cryptography;
using System.Text;
using Book.Common.Dtos;
using Book.Common.Exceptions;
using Book.DB;
using Book.DB.Enums;
using Book.Service.Services;
using Book.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Book.API.Controllers;


[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly ApplicationDbContext _context;

    private readonly UserService _userService;

    private readonly BookBaseService _baseService;

    public AuthController(AuthService authService, ApplicationDbContext context, UserService userService , BookBaseService baseService)
    {
        _authService = authService;
        _context = context;
        _userService = userService;
        _baseService = baseService;

    }



    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto loginDto)
    {
        try
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Phone == loginDto.Phone);

            if (user == null || !VerifyPassword(loginDto.Password, user.PasswordHash))
                return Unauthorized(new { message = "Invalid userName or password." });


            var tokenResponse = _authService.GenerateJwtToken(user);
            return Ok(tokenResponse);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while processing your request.", details = ex.Message });
        }
    }

 [HttpPost("register")]
    public async Task<HttpResponse<UserDto>> AddAsync(CreateUpdateUserDto createUserDto)
    {
            return new HttpResponse<UserDto>(await _userService.RegisterAsync(createUserDto));

    }

[HttpPost("register/vendor")]
public async Task<HttpResponse<UserDto>> RegisterVendorAsync(CreateVendorDto dto)
{
    return new HttpResponse<UserDto>(await _userService.RegisterVendorAsync(dto));
}


    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(hashedBytes);
    }



    private bool VerifyPassword(string password, string passwordHash)
    {
        return HashPassword(password) == passwordHash;
    }



     [HttpGet("Me")]
     [Authorize]
        public async Task<HttpResponse<UserDto>> Me()
    {
        if (_baseService.CheckUserRole(UserRole.Vendor))
            return new HttpResponse<UserDto>(await _userService.MeAsync());
                 else
            throw new BaseException("Unauthorized", 403, new ErrorResponse("Unauthorized", 403, "You don't have Role"));

           
        }


    [HttpPost("forgot-password")]
    public async Task<HttpResponse<PasswordResetResponseDto>> ForgotPassword(
        [FromBody] ForgotPasswordRequestDto request
    )
    {
        var result = await _userService.RequestPasswordResetAsync(request, HttpContext);
        return new HttpResponse<PasswordResetResponseDto>(result);
    }

  
    [HttpPost("reset-password")]
    public async Task<HttpResponse<PasswordResetResponseDto>> ResetPassword(
        [FromBody] ResetPasswordDto request
    )
    {
        var result = await _userService.ResetPasswordAsync(request);
        return new HttpResponse<PasswordResetResponseDto>(result);
    }

 
    [HttpGet("validate-reset-token/{token}")]
    public async Task<HttpResponse<bool>> ValidateResetToken(string token)
    {
        var isValid = await _userService.ValidateResetTokenAsync(token);
        return new HttpResponse<bool>(isValid);
    }   

}