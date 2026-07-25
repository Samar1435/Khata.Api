namespace Khata.Api.Application.Models;

public class SellerDto
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public Guid EntityId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string Role { get; set; } = "Seller";
    public bool IsActive { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public long SyncVersion { get; set; }
}

public class CreateSellerRequest
{
    public Guid ClientId { get; set; }
    public Guid EntityId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string Role { get; set; } = "Seller";
    public bool IsActive { get; set; }
}
