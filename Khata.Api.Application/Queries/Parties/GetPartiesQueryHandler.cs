using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using Khata.Api.Application.Services.Parties;
using MediatR;

namespace Khata.Api.Application.Queries.Parties;

public class GetPartiesQueryHandler : IRequestHandler<GetPartiesQuery, ResponseResult<IReadOnlyList<PartyDto>>>
{
    private readonly IPartyService _partyService;

    public GetPartiesQueryHandler(IPartyService partyService)
    {
        _partyService = partyService;
    }

    public async Task<ResponseResult<IReadOnlyList<PartyDto>>> Handle(GetPartiesQuery request, CancellationToken cancellationToken)
    {
        return await _partyService.ListAsync(request.EntityId, cancellationToken).ConfigureAwait(false);
    }
}
