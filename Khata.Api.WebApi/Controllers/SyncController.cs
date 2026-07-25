using Khata.Api.Application.Commands.Sync;
using Khata.Api.Application.Models;
using Khata.Api.Application.Queries.Sync;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Khata.Api.WebApi.Controllers;

[Authorize]
[Route("api/v1/sync")]
public class SyncController : BaseApiController
{
    public SyncController(IMediator mediator)
        : base(mediator)
    {
    }

    [HttpPost("push")]
    public async Task<IActionResult> Push([FromBody] SyncPushRequest request, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new PushSyncCommand(GetUserId(), request), cancellationToken);
        return ResponseHandler(result);
    }

    [HttpGet("pull")]
    public async Task<IActionResult> Pull([FromQuery] Guid entityId, [FromQuery] long since, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new PullSyncQuery(GetUserId(), entityId, since), cancellationToken);
        return ResponseHandler(result);
    }
}
