namespace Book.Common.Dtos;

public class VendorProfileDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public required string ShopeName { get; set; }
    public required string Address { get; set; }
    public string? AddressTwo { get; set; }
    public required string Description { get; set; }
    public string? Info { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? ProfileImagePath { get; set; }
}
