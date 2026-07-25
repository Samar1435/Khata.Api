using Khata.Api.Application.Commands.Entries;
using Khata.Api.Application.Models;
using Khata.Api.Application.Queries.Entries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Khata.Api.WebApi.Controllers;

[Authorize]
[Route("api/v1/entities/{entityId:guid}/parties/{partyId:guid}/entries")]
public class EntriesController : BaseApiController
{
    public EntriesController(IMediator mediator)
        : base(mediator)
    {
    }

    [HttpGet]
    public async Task<IActionResult> List(Guid entityId, Guid partyId, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetLedgerEntriesQuery(entityId, partyId), cancellationToken);
        return ResponseHandler(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Guid entityId, Guid partyId, [FromBody] CreateLedgerEntryRequest request, CancellationToken cancellationToken)
    {
        request.EntityId = entityId;
        request.PartyId = partyId;
        var result = await Mediator.Send(new CreateLedgerEntryCommand(request), cancellationToken);
        return ResponseHandler(result);
    }
}
