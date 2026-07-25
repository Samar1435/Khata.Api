using Khata.Api.Application.Models;
using Khata.Api.Application.Ports;
using Khata.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Khata.Api.Infrastructure.PersistentAdapters.PostgreSQL.Repositories;

public class SellerRepository : ISellerRepository
{
    private readonly KhataDbContext _dbContext;
    private readonly SyncVersionAllocator _syncVersionAllocator;

    public SellerRepository(KhataDbContext dbContext, SyncVersionAllocator syncVersionAllocator)
    {
        _dbContext = dbContext;
        _syncVersionAllocator = syncVersionAllocator;
    }

    public async Task<SellerDto> CreateAsync(CreateSellerRequest request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var seller = new Seller
        {
            Id = Guid.NewGuid(),
            ClientId = request.ClientId,
            EntityId = request.EntityId,
            Name = request.Name,
            PhoneNumber = request.PhoneNumber,
            Role = string.IsNullOrWhiteSpace(request.Role) ? "Seller" : request.Role,
            IsActive = request.IsActive,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            SyncVersion = await _syncVersionAllocator.NextAsync(cancellationToken).ConfigureAwait(false),
            IsDeleted = false
        };

        _dbContext.Sellers.Add(seller);
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Map(seller);
    }

    public async Task<IReadOnlyList<SellerDto>> ListByEntityAsync(Guid entityId, CancellationToken cancellationToken)
    {
        var list = await _dbContext.Sellers
            .AsNoTracking()
            .Where(s => s.EntityId == entityId && !s.IsDeleted)
            .OrderBy(s => s.Name)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return list.Select(Map).ToList();
    }

    private static SellerDto Map(Seller seller)
    {
        return new SellerDto
        {
            Id = seller.Id,
            ClientId = seller.ClientId,
            EntityId = seller.EntityId,
            Name = seller.Name,
            PhoneNumber = seller.PhoneNumber,
            Role = seller.Role,
            IsActive = seller.IsActive,
            UpdatedAtUtc = seller.UpdatedAtUtc,
            SyncVersion = seller.SyncVersion
        };
    }
}
