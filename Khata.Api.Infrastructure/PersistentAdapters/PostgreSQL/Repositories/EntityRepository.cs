using Khata.Api.Application.Models;
using Khata.Api.Application.Ports;
using Khata.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Khata.Api.Infrastructure.PersistentAdapters.PostgreSQL.Repositories;

public class EntityRepository : IEntityRepository
{
    private readonly KhataDbContext _dbContext;
    private readonly SyncVersionAllocator _syncVersionAllocator;

    public EntityRepository(KhataDbContext dbContext, SyncVersionAllocator syncVersionAllocator)
    {
        _dbContext = dbContext;
        _syncVersionAllocator = syncVersionAllocator;
    }

    public async Task<KhataEntity> CreateAsync(Guid userId, CreateEntityRequest request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var entity = new KhataEntity
        {
            Id = Guid.NewGuid(),
            ClientId = request.ClientId,
            UserId = userId,
            Name = request.Name,
            EntityType = request.EntityType,
            BusinessCategory = request.BusinessCategory,
            CurrencyCode = request.CurrencyCode,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            SyncVersion = await _syncVersionAllocator.NextAsync(cancellationToken).ConfigureAwait(false),
            IsDeleted = false
        };

        _dbContext.Entities.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return entity;
    }

    public async Task<IReadOnlyList<EntityDto>> ListByUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        var list = await _dbContext.Entities
            .AsNoTracking()
            .Where(e => e.UserId == userId && !e.IsDeleted)
            .OrderBy(e => e.EntityType)
            .ThenBy(e => e.Name)
            .Select(e => new EntityDto
            {
                Id = e.Id,
                ClientId = e.ClientId,
                Name = e.Name,
                EntityType = e.EntityType,
                BusinessCategory = e.BusinessCategory,
                CurrencyCode = e.CurrencyCode,
                UpdatedAtUtc = e.UpdatedAtUtc,
                SyncVersion = e.SyncVersion
            })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return list;
    }

    public async Task<KhataEntity?> GetByIdAsync(Guid entityId, Guid userId, CancellationToken cancellationToken)
    {
        return await _dbContext.Entities
            .FirstOrDefaultAsync(e => e.Id == entityId && e.UserId == userId && !e.IsDeleted, cancellationToken)
            .ConfigureAwait(false);
    }
}
