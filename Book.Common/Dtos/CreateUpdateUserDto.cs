using System.ComponentModel.DataAnnotations;
using Book.DB.Enums;

namespace Book.Common.Dtos;

public class CreateUpdateUserDto
{
    [EmailAddress]
    public required string Email { get; set; }

    [Required]
    [Phone]
    public required string Phone { get; set; }

    [Required]
    [MinLength(6)]
    public required string Password { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public required string FullName { get; set; }

    [Required]
    public UserRole Role { get; set; }

    public bool IsActive { get; set; } = true;

    public string? ProfileImagePath { get; set; }
}
