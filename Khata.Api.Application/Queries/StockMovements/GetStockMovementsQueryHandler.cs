using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using Khata.Api.Application.Services.StockMovements;
using MediatR;

namespace Khata.Api.Application.Queries.StockMovements;

public class GetStockMovementsQueryHandler
    : IRequestHandler<GetStockMovementsQuery, ResponseResult<IReadOnlyList<StockMovementDto>>>
{
    private readonly IStockMovementService _stockMovementService;

    public GetStockMovementsQueryHandler(IStockMovementService stockMovementService)
    {
        _stockMovementService = stockMovementService;
    }

    public async Task<ResponseResult<IReadOnlyList<StockMovementDto>>> Handle(
        GetStockMovementsQuery request,
        CancellationToken cancellationToken)
    {
        return await _stockMovementService
            .ListByProductAsync(request.EntityId, request.ProductId, cancellationToken)
            .ConfigureAwait(false);
    }
}
