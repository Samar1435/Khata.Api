using Khata.Api.Application.Models;
using Khata.Api.Application.Ports;
using Khata.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Khata.Api.Infrastructure.PersistentAdapters.PostgreSQL.Repositories;

public class PartyRepository : IPartyRepository
{
    private readonly KhataDbContext _dbContext;
    private readonly SyncVersionAllocator _syncVersionAllocator;

    public PartyRepository(KhataDbContext dbContext, SyncVersionAllocator syncVersionAllocator)
    {
        _dbContext = dbContext;
        _syncVersionAllocator = syncVersionAllocator;
    }

    public async Task<PartyDto> CreateAsync(CreatePartyRequest request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var party = new Party
        {
            Id = Guid.NewGuid(),
            ClientId = request.ClientId,
            EntityId = request.EntityId,
            Name = request.Name,
            PhoneNumber = request.PhoneNumber,
            PartyType = request.PartyType,
            Notes = request.Notes,
            Balance = 0m,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            SyncVersion = await _syncVersionAllocator.NextAsync(cancellationToken).ConfigureAwait(false),
            IsDeleted = false
        };

        _dbContext.Parties.Add(party);
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Map(party);
    }

    public async Task<IReadOnlyList<PartyDto>> ListByEntityAsync(Guid entityId, CancellationToken cancellationToken)
    {
        var list = await _dbContext.Parties
            .AsNoTracking()
            .Where(p => p.EntityId == entityId && !p.IsDeleted)
            .OrderByDescending(p => p.Balance < 0 ? -p.Balance : p.Balance)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return list.Select(Map).ToList();
    }

    public async Task<PartyDto?> GetByIdAsync(Guid partyId, Guid entityId, CancellationToken cancellationToken)
    {
        var party = await _dbContext.Parties
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == partyId && p.EntityId == entityId && !p.IsDeleted, cancellationToken)
            .ConfigureAwait(false);

        if (party == null)
        {
            return null;
        }

        return Map(party);
    }

    private static PartyDto Map(Party party)
    {
        return new PartyDto
        {
            Id = party.Id,
            ClientId = party.ClientId,
            EntityId = party.EntityId,
            Name = party.Name,
            PhoneNumber = party.PhoneNumber,
            PartyType = party.PartyType,
            Balance = party.Balance,
            Notes = party.Notes,
            UpdatedAtUtc = party.UpdatedAtUtc,
            SyncVersion = party.SyncVersion
        };
    }
}
