using System.ComponentModel.DataAnnotations;

namespace Book.Common.Dtos;



public class ForgotPasswordRequestDto
{
    [Required]
    [EmailAddress]
    public required string Email { get; set; }
}

public class ResetPasswordDto
{
    [Required]
    public required string Token { get; set; }

    [Required]
    [MinLength(6)]
    public required string NewPassword { get; set; }

    [Required]
    [Compare("NewPassword")]
    public required string ConfirmPassword { get; set; }
}

public class PasswordResetResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; }
}