using Khata.Api.Domain.Enums;

namespace Khata.Api.Application.Models;

public class StockMovementDto
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public Guid EntityId { get; set; }
    public Guid ProductId { get; set; }
    public StockMovementType MovementType { get; set; }
    public decimal Quantity { get; set; }
    public string? Note { get; set; }
    public DateTime MovementDateUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public long SyncVersion { get; set; }
}

public class CreateStockMovementRequest
{
    public Guid ClientId { get; set; }
    public Guid EntityId { get; set; }
    public Guid ProductId { get; set; }
    public StockMovementType MovementType { get; set; }
    public decimal Quantity { get; set; }
    public string? Note { get; set; }
    public DateTime MovementDateUtc { get; set; }
}
