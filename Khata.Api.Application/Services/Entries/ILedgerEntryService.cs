using Khata.Api.Application.Common;
using Khata.Api.Application.Models;

namespace Khata.Api.Application.Services.Entries;

public interface ILedgerEntryService
{
    Task<ResponseResult<LedgerEntryDto>> CreateAsync(CreateLedgerEntryRequest request, CancellationToken cancellationToken);
    Task<ResponseResult<IReadOnlyList<LedgerEntryDto>>> ListByPartyAsync(Guid entityId, Guid partyId, CancellationToken cancellationToken);
}
