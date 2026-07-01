namespace Book.Common.Dtos;

public class RatingDto
{
    public Guid Id { get; set; }
    public Guid VendorProfileId { get; set; }
    public Guid ClientId { get; set; }
    public Guid ServiceId { get; set; }
    public int RatingValue { get; set; }
    public required string Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}
