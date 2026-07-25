using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using MediatR;

namespace Khata.Api.Application.Queries.StockMovements;

public record GetStockMovementsQuery(Guid EntityId, Guid ProductId)
    : IRequest<ResponseResult<IReadOnlyList<StockMovementDto>>>;
