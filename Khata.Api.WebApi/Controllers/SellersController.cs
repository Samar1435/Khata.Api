using Khata.Api.Application.Commands.Sellers;
using Khata.Api.Application.Models;
using Khata.Api.Application.Queries.Sellers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Khata.Api.WebApi.Controllers;

[Authorize]
[Route("api/v1/entities/{entityId:guid}/sellers")]
public class SellersController : BaseApiController
{
    public SellersController(IMediator mediator)
        : base(mediator)
    {
    }

    [HttpGet]
    public async Task<IActionResult> List(Guid entityId, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetSellersQuery(entityId), cancellationToken);
        return ResponseHandler(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        Guid entityId,
        [FromBody] CreateSellerRequest request,
        CancellationToken cancellationToken)
    {
        request.EntityId = entityId;
        var result = await Mediator.Send(new CreateSellerCommand(request), cancellationToken);
        return ResponseHandler(result);
    }
}
