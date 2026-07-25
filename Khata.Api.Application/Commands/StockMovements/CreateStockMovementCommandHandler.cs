using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using Khata.Api.Application.Services.StockMovements;
using MediatR;

namespace Khata.Api.Application.Commands.StockMovements;

public class CreateStockMovementCommandHandler
    : IRequestHandler<CreateStockMovementCommand, ResponseResult<StockMovementDto>>
{
    private readonly IStockMovementService _stockMovementService;

    public CreateStockMovementCommandHandler(IStockMovementService stockMovementService)
    {
        _stockMovementService = stockMovementService;
    }

    public async Task<ResponseResult<StockMovementDto>> Handle(
        CreateStockMovementCommand request,
        CancellationToken cancellationToken)
    {
        return await _stockMovementService.CreateAsync(request.Request, cancellationToken).ConfigureAwait(false);
    }
}
