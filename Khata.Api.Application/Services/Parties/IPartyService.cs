using Khata.Api.Application.Common;
using Khata.Api.Application.Models;

namespace Khata.Api.Application.Services.Parties;

public interface IPartyService
{
    Task<ResponseResult<PartyDto>> CreateAsync(CreatePartyRequest request, CancellationToken cancellationToken);
    Task<ResponseResult<IReadOnlyList<PartyDto>>> ListAsync(Guid entityId, CancellationToken cancellationToken);
}
