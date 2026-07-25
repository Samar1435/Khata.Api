using Khata.Api.Application.Commands.StockMovements;
using Khata.Api.Application.Models;
using Khata.Api.Application.Queries.StockMovements;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Khata.Api.WebApi.Controllers;

[Authorize]
[Route("api/v1/entities/{entityId:guid}/products/{productId:guid}/stock-movements")]
public class StockMovementsController : BaseApiController
{
    public StockMovementsController(IMediator mediator)
        : base(mediator)
    {
    }

    [HttpGet]
    public async Task<IActionResult> List(Guid entityId, Guid productId, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetStockMovementsQuery(entityId, productId), cancellationToken);
        return ResponseHandler(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        Guid entityId,
        Guid productId,
        [FromBody] CreateStockMovementRequest request,
        CancellationToken cancellationToken)
    {
        request.EntityId = entityId;
        request.ProductId = productId;
        var result = await Mediator.Send(new CreateStockMovementCommand(request), cancellationToken);
        return ResponseHandler(result);
    }
}
