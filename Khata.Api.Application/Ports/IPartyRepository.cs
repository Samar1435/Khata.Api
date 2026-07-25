using Khata.Api.Application.Models;

namespace Khata.Api.Application.Ports;

public interface IPartyRepository
{
    Task<PartyDto> CreateAsync(CreatePartyRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<PartyDto>> ListByEntityAsync(Guid entityId, CancellationToken cancellationToken);
    Task<PartyDto?> GetByIdAsync(Guid partyId, Guid entityId, CancellationToken cancellationToken);
}
