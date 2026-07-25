using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using Khata.Api.Application.Ports;

namespace Khata.Api.Application.Services.Entries;

public class LedgerEntryService : ILedgerEntryService
{
    private readonly ILedgerEntryRepository _ledgerEntryRepository;

    public LedgerEntryService(ILedgerEntryRepository ledgerEntryRepository)
    {
        _ledgerEntryRepository = ledgerEntryRepository;
    }

    public async Task<ResponseResult<LedgerEntryDto>> CreateAsync(CreateLedgerEntryRequest request, CancellationToken cancellationToken)
    {
        var entry = await _ledgerEntryRepository.CreateAsync(request, cancellationToken).ConfigureAwait(false);
        return ResponseResult<LedgerEntryDto>.Ok(entry);
    }

    public async Task<ResponseResult<IReadOnlyList<LedgerEntryDto>>> ListByPartyAsync(Guid entityId, Guid partyId, CancellationToken cancellationToken)
    {
        var list = await _ledgerEntryRepository.ListByPartyAsync(entityId, partyId, cancellationToken).ConfigureAwait(false);
        return ResponseResult<IReadOnlyList<LedgerEntryDto>>.Ok(list);
    }
}
