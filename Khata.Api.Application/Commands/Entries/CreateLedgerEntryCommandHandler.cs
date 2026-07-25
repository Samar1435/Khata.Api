using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using Khata.Api.Application.Services.Entries;
using MediatR;

namespace Khata.Api.Application.Commands.Entries;

public class CreateLedgerEntryCommandHandler : IRequestHandler<CreateLedgerEntryCommand, ResponseResult<LedgerEntryDto>>
{
    private readonly ILedgerEntryService _ledgerEntryService;

    public CreateLedgerEntryCommandHandler(ILedgerEntryService ledgerEntryService)
    {
        _ledgerEntryService = ledgerEntryService;
    }

    public async Task<ResponseResult<LedgerEntryDto>> Handle(CreateLedgerEntryCommand request, CancellationToken cancellationToken)
    {
        return await _ledgerEntryService.CreateAsync(request.Request, cancellationToken).ConfigureAwait(false);
    }
}
