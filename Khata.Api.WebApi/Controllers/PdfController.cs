using Khata.Api.Application.Ports;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Khata.Api.WebApi.Controllers;

[Authorize]
[Route("api/v1/pdf")]
public class PdfController : BaseApiController
{
    private readonly IPdfService _pdfService;

    public PdfController(IMediator mediator, IPdfService pdfService)
        : base(mediator)
    {
        _pdfService = pdfService;
    }

    [HttpPost("party-statement")]
    public async Task<IActionResult> PartyStatement([FromQuery] Guid entityId, [FromQuery] Guid partyId, CancellationToken cancellationToken)
    {
        var bytes = await _pdfService.GeneratePartyStatementAsync(entityId, partyId, cancellationToken);
        return File(bytes, "application/pdf", $"statement-{partyId}.pdf");
    }
}
