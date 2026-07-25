using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using Khata.Api.Application.Ports;

namespace Khata.Api.Application.Services.Parties;

public class PartyService : IPartyService
{
    private readonly IPartyRepository _partyRepository;

    public PartyService(IPartyRepository partyRepository)
    {
        _partyRepository = partyRepository;
    }

    public async Task<ResponseResult<PartyDto>> CreateAsync(CreatePartyRequest request, CancellationToken cancellationToken)
    {
        var party = await _partyRepository.CreateAsync(request, cancellationToken).ConfigureAwait(false);
        return ResponseResult<PartyDto>.Ok(party);
    }

    public async Task<ResponseResult<IReadOnlyList<PartyDto>>> ListAsync(Guid entityId, CancellationToken cancellationToken)
    {
        var list = await _partyRepository.ListByEntityAsync(entityId, cancellationToken).ConfigureAwait(false);
        return ResponseResult<IReadOnlyList<PartyDto>>.Ok(list);
    }
}
