using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using Khata.Api.Application.Ports;

namespace Khata.Api.Application.Services.Entities;

public class EntityService : IEntityService
{
    private readonly IEntityRepository _entityRepository;

    public EntityService(IEntityRepository entityRepository)
    {
        _entityRepository = entityRepository;
    }

    public async Task<ResponseResult<EntityDto>> CreateAsync(Guid userId, CreateEntityRequest request, CancellationToken cancellationToken)
    {
        var entity = await _entityRepository.CreateAsync(userId, request, cancellationToken).ConfigureAwait(false);
        return ResponseResult<EntityDto>.Ok(new EntityDto
        {
            Id = entity.Id,
            ClientId = entity.ClientId,
            Name = entity.Name,
            EntityType = entity.EntityType,
            BusinessCategory = entity.BusinessCategory,
            CurrencyCode = entity.CurrencyCode,
            UpdatedAtUtc = entity.UpdatedAtUtc,
            SyncVersion = entity.SyncVersion
        });
    }

    public async Task<ResponseResult<IReadOnlyList<EntityDto>>> ListAsync(Guid userId, CancellationToken cancellationToken)
    {
        var list = await _entityRepository.ListByUserAsync(userId, cancellationToken).ConfigureAwait(false);
        return ResponseResult<IReadOnlyList<EntityDto>>.Ok(list);
    }
}
