using Khata.Api.Application.Commands.Entities;
using Khata.Api.Application.Models;
using Khata.Api.Application.Queries.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Khata.Api.WebApi.Controllers;

[Authorize]
[Route("api/v1/entities")]
public class EntitiesController : BaseApiController
{
    public EntitiesController(IMediator mediator)
        : base(mediator)
    {
    }

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetEntitiesQuery(GetUserId()), cancellationToken);
        return ResponseHandler(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEntityRequest request, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new CreateEntityCommand(GetUserId(), request), cancellationToken);
        return ResponseHandler(result);
    }
}
