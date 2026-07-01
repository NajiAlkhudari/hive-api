namespace Book.Common.Dtos;

public class ClientDto
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string PhoneNumber { get; set; }
    public string? Info { get; set; }
}
