using Khata.Api.Domain.Enums;

namespace Khata.Api.Domain.Entities;

public class KhataEntity
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public EntityType EntityType { get; set; }
    public string? BusinessCategory { get; set; }
    public string CurrencyCode { get; set; } = "INR";
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public long SyncVersion { get; set; }
    public bool IsDeleted { get; set; }
}
