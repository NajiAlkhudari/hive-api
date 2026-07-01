using Book.DB.Enums;

namespace Book.Common.Dtos;

public class UserDto
{
    public Guid Id { get; set; }
    public required string Email { get; set; }
    public required string Phone { get; set; }
    public required string FullName { get; set; }
    public UserRole Role { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
        public VendorProfileDto? VendorProfile { get; set; }
    public string? ProfileImagePath { get; set; }

}
