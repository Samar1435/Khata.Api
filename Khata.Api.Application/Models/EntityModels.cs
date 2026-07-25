using Khata.Api.Domain.Enums;

namespace Khata.Api.Application.Models;

public class EntityDto
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public string Name { get; set; } = string.Empty;
    public EntityType EntityType { get; set; }
    public string? BusinessCategory { get; set; }
    public string CurrencyCode { get; set; } = "INR";
    public DateTime UpdatedAtUtc { get; set; }
    public long SyncVersion { get; set; }
}

public class CreateEntityRequest
{
    public Guid ClientId { get; set; }
    public string Name { get; set; } = string.Empty;
    public EntityType EntityType { get; set; }
    public string? BusinessCategory { get; set; }
    public string CurrencyCode { get; set; } = "INR";
}
