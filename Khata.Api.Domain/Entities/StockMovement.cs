using Khata.Api.Domain.Enums;

namespace Khata.Api.Domain.Entities;

public class StockMovement
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public Guid EntityId { get; set; }
    public Guid ProductId { get; set; }
    public StockMovementType MovementType { get; set; }
    public decimal Quantity { get; set; }
    public string? Note { get; set; }
    public DateTime MovementDateUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public long SyncVersion { get; set; }
    public bool IsDeleted { get; set; }
}
