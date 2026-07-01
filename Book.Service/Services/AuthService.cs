using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Book.Common.Dtos;
using Book.DB.Tenancy;
using Book.DB.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Book.Service.Services;

public class AuthService
{
    private readonly IConfiguration _configuration;
    private readonly ICurrentTenantService _currentTenantService;

    public AuthService(IConfiguration configuration, ICurrentTenantService currentTenantService)
    {
        _configuration = configuration;
        _currentTenantService = currentTenantService;
    }



    public TokenResponseDto GenerateJwtToken(User user)
    {
        try
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim("UserId", user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.MobilePhone, user.Phone),
            new Claim(ClaimTypes.Role, ((int)user.Role).ToString())
        };

            if (_currentTenantService.TenantId.HasValue)
            {
                claims.Add(new Claim("tenant_id", _currentTenantService.TenantId.Value.ToString()));
            }

            if (!string.IsNullOrWhiteSpace(_currentTenantService.TenantSlug))
            {
                claims.Add(new Claim("tenant_slug", _currentTenantService.TenantSlug));
            }

            var expiresAt = DateTime.UtcNow.AddYears(1);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials
            );

            return new TokenResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Role = (int)user.Role,
                ExpiresAt = expiresAt,
            };
        }
        catch (Exception ex)
        {
            throw new Exception("Error generating JWT token.", ex);
        }
    }
        

        
    

}
