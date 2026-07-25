using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using Khata.Api.Application.Ports;

namespace Khata.Api.Application.Services.StockMovements;

public class StockMovementService : IStockMovementService
{
    private readonly IStockMovementRepository _stockMovementRepository;

    public StockMovementService(IStockMovementRepository stockMovementRepository)
    {
        _stockMovementRepository = stockMovementRepository;
    }

    public async Task<ResponseResult<StockMovementDto>> CreateAsync(CreateStockMovementRequest request, CancellationToken cancellationToken)
    {
        var movement = await _stockMovementRepository.CreateAsync(request, cancellationToken).ConfigureAwait(false);
        return ResponseResult<StockMovementDto>.Ok(movement);
    }

    public async Task<ResponseResult<IReadOnlyList<StockMovementDto>>> ListByProductAsync(
        Guid entityId,
        Guid productId,
        CancellationToken cancellationToken)
    {
        var list = await _stockMovementRepository
            .ListByProductAsync(entityId, productId, cancellationToken)
            .ConfigureAwait(false);
        return ResponseResult<IReadOnlyList<StockMovementDto>>.Ok(list);
    }
}
