using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using Khata.Api.Application.Services.Entities;
using MediatR;

namespace Khata.Api.Application.Commands.Entities;

public class CreateEntityCommandHandler : IRequestHandler<CreateEntityCommand, ResponseResult<EntityDto>>
{
    private readonly IEntityService _entityService;

    public CreateEntityCommandHandler(IEntityService entityService)
    {
        _entityService = entityService;
    }

    public async Task<ResponseResult<EntityDto>> Handle(CreateEntityCommand request, CancellationToken cancellationToken)
    {
        return await _entityService.CreateAsync(request.UserId, request.Request, cancellationToken).ConfigureAwait(false);
    }
}
