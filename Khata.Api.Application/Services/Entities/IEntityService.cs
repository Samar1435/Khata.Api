using Khata.Api.Application.Common;
using Khata.Api.Application.Models;

namespace Khata.Api.Application.Services.Entities;

public interface IEntityService
{
    Task<ResponseResult<EntityDto>> CreateAsync(Guid userId, CreateEntityRequest request, CancellationToken cancellationToken);
    Task<ResponseResult<IReadOnlyList<EntityDto>>> ListAsync(Guid userId, CancellationToken cancellationToken);
}
