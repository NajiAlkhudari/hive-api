using System.ComponentModel.DataAnnotations;

namespace Book.Common.Dtos;

public class CreateVendorDto
{
public required string Email { get; set; }
    public required string Phone { get; set; }
    public required string FullName { get; set; }
    public required string Password { get; set; }

    // بيانات ملف البائع
    public required string ShopeName { get; set; }
    public required string Address { get; set; }
    public string? AddressTwo { get; set; }
    public required string Description { get; set; }
    public string? Info { get; set; }
    public string? ProfileImagePath { get; set; }
}