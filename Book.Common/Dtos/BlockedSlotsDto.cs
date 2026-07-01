namespace Book.Common.Dtos;

public class BlockedSlotsDto
{
    public Guid Id { get; set; }
    public Guid VendorProfileId { get; set; }
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public string Reason { get; set; }
}
