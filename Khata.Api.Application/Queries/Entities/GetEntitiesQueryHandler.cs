using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using Khata.Api.Application.Services.Entities;
using MediatR;

namespace Khata.Api.Application.Queries.Entities;

public class GetEntitiesQueryHandler : IRequestHandler<GetEntitiesQuery, ResponseResult<IReadOnlyList<EntityDto>>>
{
    private readonly IEntityService _entityService;

    public GetEntitiesQueryHandler(IEntityService entityService)
    {
        _entityService = entityService;
    }

    public async Task<ResponseResult<IReadOnlyList<EntityDto>>> Handle(GetEntitiesQuery request, CancellationToken cancellationToken)
    {
        return await _entityService.ListAsync(request.UserId, cancellationToken).ConfigureAwait(false);
    }
}
