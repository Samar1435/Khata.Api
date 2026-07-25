using Khata.Api.Application.Models;

namespace Khata.Api.Application.Ports;

public interface ILedgerEntryRepository
{
    Task<LedgerEntryDto> CreateAsync(CreateLedgerEntryRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<LedgerEntryDto>> ListByPartyAsync(Guid entityId, Guid partyId, CancellationToken cancellationToken);
}
