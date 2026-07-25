using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using MediatR;

namespace Khata.Api.Application.Commands.StockMovements;

public record CreateStockMovementCommand(CreateStockMovementRequest Request)
    : IRequest<ResponseResult<StockMovementDto>>;
