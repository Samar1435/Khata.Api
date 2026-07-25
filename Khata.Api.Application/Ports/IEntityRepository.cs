using Khata.Api.Application.Models;
using Khata.Api.Domain.Entities;

namespace Khata.Api.Application.Ports;

public interface IEntityRepository
{
    Task<KhataEntity> CreateAsync(Guid userId, CreateEntityRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<EntityDto>> ListByUserAsync(Guid userId, CancellationToken cancellationToken);
    Task<KhataEntity?> GetByIdAsync(Guid entityId, Guid userId, CancellationToken cancellationToken);
}
