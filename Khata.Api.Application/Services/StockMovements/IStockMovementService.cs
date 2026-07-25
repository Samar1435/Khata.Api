using Khata.Api.Application.Common;
using Khata.Api.Application.Models;

namespace Khata.Api.Application.Services.StockMovements;

public interface IStockMovementService
{
    Task<ResponseResult<StockMovementDto>> CreateAsync(CreateStockMovementRequest request, CancellationToken cancellationToken);
    Task<ResponseResult<IReadOnlyList<StockMovementDto>>> ListByProductAsync(Guid entityId, Guid productId, CancellationToken cancellationToken);
}
