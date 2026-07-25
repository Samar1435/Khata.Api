using Khata.Api.Application.Models;

namespace Khata.Api.Application.Ports;

public interface IStockMovementRepository
{
    Task<StockMovementDto> CreateAsync(CreateStockMovementRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<StockMovementDto>> ListByProductAsync(Guid entityId, Guid productId, CancellationToken cancellationToken);
}
