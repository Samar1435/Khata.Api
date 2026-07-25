using Khata.Api.Domain.Enums;

namespace Khata.Api.Domain.Entities;

public class Party
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public Guid EntityId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public PartyType PartyType { get; set; }
    public decimal Balance { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public long SyncVersion { get; set; }
    public bool IsDeleted { get; set; }
}
