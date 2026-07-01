using Book.DB.Enums;

namespace Book.Common.Dtos;

public class ServiceDto
{
    public Guid Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string Info { get; set; }
    public decimal Price { get; set; }
    public int DurationInMinutes { get; set; }
    public ServiceStatus ServiceStatus { get; set; }
    public Guid? UserId { get; set; }
    public Guid VendorProfileId { get; set; }

        public string VendorShopName { get; set; } = string.Empty;
    public string VendorFullName { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
}
