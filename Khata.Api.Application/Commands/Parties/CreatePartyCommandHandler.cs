using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using Khata.Api.Application.Services.Parties;
using MediatR;

namespace Khata.Api.Application.Commands.Parties;

public class CreatePartyCommandHandler : IRequestHandler<CreatePartyCommand, ResponseResult<PartyDto>>
{
    private readonly IPartyService _partyService;

    public CreatePartyCommandHandler(IPartyService partyService)
    {
        _partyService = partyService;
    }

    public async Task<ResponseResult<PartyDto>> Handle(CreatePartyCommand request, CancellationToken cancellationToken)
    {
        return await _partyService.CreateAsync(request.Request, cancellationToken).ConfigureAwait(false);
    }
}
