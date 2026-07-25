using Khata.Api.Application.Commands.Parties;
using Khata.Api.Application.Models;
using Khata.Api.Application.Queries.Parties;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Khata.Api.WebApi.Controllers;

[Authorize]
[Route("api/v1/entities/{entityId:guid}/parties")]
public class PartiesController : BaseApiController
{
    public PartiesController(IMediator mediator)
        : base(mediator)
    {
    }

    [HttpGet]
    public async Task<IActionResult> List(Guid entityId, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetPartiesQuery(entityId), cancellationToken);
        return ResponseHandler(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Guid entityId, [FromBody] CreatePartyRequest request, CancellationToken cancellationToken)
    {
        request.EntityId = entityId;
        var result = await Mediator.Send(new CreatePartyCommand(request), cancellationToken);
        return ResponseHandler(result);
    }
}
