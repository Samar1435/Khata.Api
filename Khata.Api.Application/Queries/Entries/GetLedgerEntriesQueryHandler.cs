using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using Khata.Api.Application.Services.Entries;
using MediatR;

namespace Khata.Api.Application.Queries.Entries;

public class GetLedgerEntriesQueryHandler : IRequestHandler<GetLedgerEntriesQuery, ResponseResult<IReadOnlyList<LedgerEntryDto>>>
{
    private readonly ILedgerEntryService _ledgerEntryService;

    public GetLedgerEntriesQueryHandler(ILedgerEntryService ledgerEntryService)
    {
        _ledgerEntryService = ledgerEntryService;
    }

    public async Task<ResponseResult<IReadOnlyList<LedgerEntryDto>>> Handle(GetLedgerEntriesQuery request, CancellationToken cancellationToken)
    {
        return await _ledgerEntryService.ListByPartyAsync(request.EntityId, request.PartyId, cancellationToken).ConfigureAwait(false);
    }
}
