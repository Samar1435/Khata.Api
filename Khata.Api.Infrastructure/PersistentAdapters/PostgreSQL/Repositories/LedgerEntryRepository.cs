using Khata.Api.Application.Models;
using Khata.Api.Application.Ports;
using Khata.Api.Domain.Entities;
using Khata.Api.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Khata.Api.Infrastructure.PersistentAdapters.PostgreSQL.Repositories;

public class LedgerEntryRepository : ILedgerEntryRepository
{
    private readonly KhataDbContext _dbContext;
    private readonly SyncVersionAllocator _syncVersionAllocator;

    public LedgerEntryRepository(KhataDbContext dbContext, SyncVersionAllocator syncVersionAllocator)
    {
        _dbContext = dbContext;
        _syncVersionAllocator = syncVersionAllocator;
    }

    public async Task<LedgerEntryDto> CreateAsync(CreateLedgerEntryRequest request, CancellationToken cancellationToken)
    {
        await using var transaction = await _dbContext.Database
            .BeginTransactionAsync(cancellationToken)
            .ConfigureAwait(false);

        var now = DateTime.UtcNow;
        var entry = new LedgerEntry
        {
            Id = Guid.NewGuid(),
            ClientId = request.ClientId,
            EntityId = request.EntityId,
            PartyId = request.PartyId,
            EntryType = request.EntryType,
            Amount = request.Amount,
            Note = request.Note,
            EntryDateUtc = request.EntryDateUtc == default ? now : request.EntryDateUtc,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            SyncVersion = await _syncVersionAllocator.NextAsync(cancellationToken).ConfigureAwait(false),
            IsDeleted = false
        };

        _dbContext.LedgerEntries.Add(entry);

        var party = await _dbContext.Parties
            .FirstOrDefaultAsync(p => p.Id == request.PartyId && p.EntityId == request.EntityId && !p.IsDeleted, cancellationToken)
            .ConfigureAwait(false);

        if (party != null)
        {
            var delta = request.EntryType == EntryType.Gave ? request.Amount : -request.Amount;
            party.Balance += delta;
            party.UpdatedAtUtc = now;
            party.SyncVersion = await _syncVersionAllocator.NextAsync(cancellationToken).ConfigureAwait(false);
        }

        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);

        return new LedgerEntryDto
        {
            Id = entry.Id,
            ClientId = entry.ClientId,
            EntityId = entry.EntityId,
            PartyId = entry.PartyId,
            EntryType = entry.EntryType,
            Amount = entry.Amount,
            Note = entry.Note,
            EntryDateUtc = entry.EntryDateUtc,
            UpdatedAtUtc = entry.UpdatedAtUtc,
            SyncVersion = entry.SyncVersion
        };
    }

    public async Task<IReadOnlyList<LedgerEntryDto>> ListByPartyAsync(Guid entityId, Guid partyId, CancellationToken cancellationToken)
    {
        var list = await _dbContext.LedgerEntries
            .AsNoTracking()
            .Where(e => e.EntityId == entityId && e.PartyId == partyId && !e.IsDeleted)
            .OrderByDescending(e => e.EntryDateUtc)
            .Select(e => new LedgerEntryDto
            {
                Id = e.Id,
                ClientId = e.ClientId,
                EntityId = e.EntityId,
                PartyId = e.PartyId,
                EntryType = e.EntryType,
                Amount = e.Amount,
                Note = e.Note,
                EntryDateUtc = e.EntryDateUtc,
                UpdatedAtUtc = e.UpdatedAtUtc,
                SyncVersion = e.SyncVersion
            })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return list;
    }
}
