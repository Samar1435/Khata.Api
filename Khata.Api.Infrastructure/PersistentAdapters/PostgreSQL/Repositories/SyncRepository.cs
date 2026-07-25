using System.Text.Json;
using Khata.Api.Application.Models;
using Khata.Api.Application.Ports;
using Khata.Api.Domain.Entities;
using Khata.Api.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Khata.Api.Infrastructure.PersistentAdapters.PostgreSQL.Repositories;

public class SyncRepository : ISyncRepository
{
    private readonly KhataDbContext _dbContext;
    private readonly SyncVersionAllocator _syncVersionAllocator;

    public SyncRepository(KhataDbContext dbContext, SyncVersionAllocator syncVersionAllocator)
    {
        _dbContext = dbContext;
        _syncVersionAllocator = syncVersionAllocator;
    }

    public async Task<SyncPushResponse> PushAsync(Guid userId, SyncPushRequest request, CancellationToken cancellationToken)
    {
        var ownsEntity = await _dbContext.Entities
            .AnyAsync(e => e.Id == request.EntityId && e.UserId == userId && !e.IsDeleted, cancellationToken)
            .ConfigureAwait(false);

        if (!ownsEntity)
        {
            return new SyncPushResponse
            {
                Accepted = Array.Empty<SyncAckItem>(),
                Conflicts = Array.Empty<SyncConflictItem>()
            };
        }

        var accepted = new List<SyncAckItem>();
        var conflicts = new List<SyncConflictItem>();

        await using var transaction = await _dbContext.Database
            .BeginTransactionAsync(cancellationToken)
            .ConfigureAwait(false);

        foreach (var change in request.Changes)
        {
            var version = await _syncVersionAllocator.NextAsync(cancellationToken).ConfigureAwait(false);
            var applied = await ApplyChangeAsync(request.EntityId, change, version, cancellationToken).ConfigureAwait(false);
            if (applied != null)
            {
                accepted.Add(applied);
            }
            else
            {
                conflicts.Add(new SyncConflictItem
                {
                    ClientId = change.ClientId,
                    Reason = "Unsupported table or invalid payload"
                });
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);

        return new SyncPushResponse
        {
            Accepted = accepted,
            Conflicts = conflicts
        };
    }

    public async Task<SyncPullResponse> PullAsync(Guid userId, Guid entityId, long sinceCursor, CancellationToken cancellationToken)
    {
        var ownsEntity = await _dbContext.Entities
            .AnyAsync(e => e.Id == entityId && e.UserId == userId && !e.IsDeleted, cancellationToken)
            .ConfigureAwait(false);

        if (!ownsEntity)
        {
            return new SyncPullResponse
            {
                EntityId = entityId,
                Cursor = sinceCursor,
                Changes = Array.Empty<SyncChangeItem>()
            };
        }

        var changes = new List<SyncChangeItem>();

        var parties = await _dbContext.Parties
            .AsNoTracking()
            .Where(p => p.EntityId == entityId && p.SyncVersion > sinceCursor)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        foreach (var party in parties)
        {
            changes.Add(new SyncChangeItem
            {
                TableName = "parties",
                ClientId = party.ClientId,
                ServerId = party.Id,
                PayloadJson = JsonSerializer.Serialize(party),
                UpdatedAtUtc = party.UpdatedAtUtc,
                IsDeleted = party.IsDeleted
            });
        }

        var entries = await _dbContext.LedgerEntries
            .AsNoTracking()
            .Where(e => e.EntityId == entityId && e.SyncVersion > sinceCursor)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        foreach (var entry in entries)
        {
            changes.Add(new SyncChangeItem
            {
                TableName = "ledger_entries",
                ClientId = entry.ClientId,
                ServerId = entry.Id,
                PayloadJson = JsonSerializer.Serialize(entry),
                UpdatedAtUtc = entry.UpdatedAtUtc,
                IsDeleted = entry.IsDeleted
            });
        }

        var products = await _dbContext.Products
            .AsNoTracking()
            .Where(p => p.EntityId == entityId && p.SyncVersion > sinceCursor)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        foreach (var product in products)
        {
            changes.Add(new SyncChangeItem
            {
                TableName = "products",
                ClientId = product.ClientId,
                ServerId = product.Id,
                PayloadJson = JsonSerializer.Serialize(product),
                UpdatedAtUtc = product.UpdatedAtUtc,
                IsDeleted = product.IsDeleted
            });
        }

        var sellers = await _dbContext.Sellers
            .AsNoTracking()
            .Where(s => s.EntityId == entityId && s.SyncVersion > sinceCursor)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        foreach (var seller in sellers)
        {
            changes.Add(new SyncChangeItem
            {
                TableName = "sellers",
                ClientId = seller.ClientId,
                ServerId = seller.Id,
                PayloadJson = JsonSerializer.Serialize(seller),
                UpdatedAtUtc = seller.UpdatedAtUtc,
                IsDeleted = seller.IsDeleted
            });
        }

        var stockMovements = await _dbContext.StockMovements
            .AsNoTracking()
            .Where(m => m.EntityId == entityId && m.SyncVersion > sinceCursor)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        foreach (var movement in stockMovements)
        {
            changes.Add(new SyncChangeItem
            {
                TableName = "stock_movements",
                ClientId = movement.ClientId,
                ServerId = movement.Id,
                PayloadJson = JsonSerializer.Serialize(movement),
                UpdatedAtUtc = movement.UpdatedAtUtc,
                IsDeleted = movement.IsDeleted
            });
        }

        var counter = await _dbContext.SyncCounters
            .AsNoTracking()
            .SingleAsync(x => x.Id == 1, cancellationToken)
            .ConfigureAwait(false);

        return new SyncPullResponse
        {
            EntityId = entityId,
            Cursor = counter.Value,
            Changes = changes
        };
    }

    private async Task<SyncAckItem?> ApplyChangeAsync(
        Guid entityId,
        SyncChangeItem change,
        long version,
        CancellationToken cancellationToken)
    {
        switch (change.TableName)
        {
            case "parties":
                return await UpsertPartyAsync(entityId, change, version, cancellationToken).ConfigureAwait(false);
            case "ledger_entries":
                return await UpsertLedgerEntryAsync(entityId, change, version, cancellationToken).ConfigureAwait(false);
            case "products":
                return await UpsertProductAsync(entityId, change, version, cancellationToken).ConfigureAwait(false);
            case "sellers":
                return await UpsertSellerAsync(entityId, change, version, cancellationToken).ConfigureAwait(false);
            case "stock_movements":
                return await UpsertStockMovementAsync(entityId, change, version, cancellationToken).ConfigureAwait(false);
            default:
                return null;
        }
    }

    private async Task<SyncAckItem> UpsertPartyAsync(
        Guid entityId,
        SyncChangeItem change,
        long version,
        CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.Deserialize<Party>(change.PayloadJson) ?? new Party();
        var existing = await _dbContext.Parties
            .FirstOrDefaultAsync(p => p.ClientId == change.ClientId, cancellationToken)
            .ConfigureAwait(false);

        if (existing != null && existing.UpdatedAtUtc > change.UpdatedAtUtc)
        {
            return new SyncAckItem
            {
                ClientId = change.ClientId,
                ServerId = existing.Id,
                SyncVersion = existing.SyncVersion
            };
        }

        if (existing == null)
        {
            existing = new Party
            {
                Id = change.ServerId ?? Guid.NewGuid(),
                ClientId = change.ClientId,
                EntityId = entityId
            };
            _dbContext.Parties.Add(existing);
        }

        existing.Name = string.IsNullOrWhiteSpace(payload.Name) ? existing.Name : payload.Name;
        existing.PhoneNumber = payload.PhoneNumber;
        existing.PartyType = payload.PartyType == default ? PartyType.Customer : payload.PartyType;
        existing.Balance = payload.Balance;
        existing.Notes = payload.Notes;
        existing.UpdatedAtUtc = change.UpdatedAtUtc;
        existing.SyncVersion = version;
        existing.IsDeleted = change.IsDeleted;
        if (existing.CreatedAtUtc == default)
        {
            existing.CreatedAtUtc = change.UpdatedAtUtc;
        }

        return new SyncAckItem
        {
            ClientId = change.ClientId,
            ServerId = existing.Id,
            SyncVersion = version
        };
    }

    private async Task<SyncAckItem> UpsertLedgerEntryAsync(
        Guid entityId,
        SyncChangeItem change,
        long version,
        CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.Deserialize<LedgerEntry>(change.PayloadJson) ?? new LedgerEntry();
        var existing = await _dbContext.LedgerEntries
            .FirstOrDefaultAsync(e => e.ClientId == change.ClientId, cancellationToken)
            .ConfigureAwait(false);

        if (existing != null && existing.UpdatedAtUtc > change.UpdatedAtUtc)
        {
            return new SyncAckItem
            {
                ClientId = change.ClientId,
                ServerId = existing.Id,
                SyncVersion = existing.SyncVersion
            };
        }

        if (existing == null)
        {
            existing = new LedgerEntry
            {
                Id = change.ServerId ?? Guid.NewGuid(),
                ClientId = change.ClientId,
                EntityId = entityId
            };
            _dbContext.LedgerEntries.Add(existing);
        }

        existing.PartyId = payload.PartyId;
        existing.EntryType = payload.EntryType;
        existing.Amount = payload.Amount;
        existing.Note = payload.Note;
        existing.EntryDateUtc = payload.EntryDateUtc == default ? change.UpdatedAtUtc : payload.EntryDateUtc;
        existing.UpdatedAtUtc = change.UpdatedAtUtc;
        existing.SyncVersion = version;
        existing.IsDeleted = change.IsDeleted;
        if (existing.CreatedAtUtc == default)
        {
            existing.CreatedAtUtc = change.UpdatedAtUtc;
        }

        return new SyncAckItem
        {
            ClientId = change.ClientId,
            ServerId = existing.Id,
            SyncVersion = version
        };
    }

    private async Task<SyncAckItem> UpsertProductAsync(
        Guid entityId,
        SyncChangeItem change,
        long version,
        CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.Deserialize<Product>(change.PayloadJson) ?? new Product();
        var existing = await _dbContext.Products
            .FirstOrDefaultAsync(p => p.ClientId == change.ClientId, cancellationToken)
            .ConfigureAwait(false);

        if (existing != null && existing.UpdatedAtUtc > change.UpdatedAtUtc)
        {
            return new SyncAckItem
            {
                ClientId = change.ClientId,
                ServerId = existing.Id,
                SyncVersion = existing.SyncVersion
            };
        }

        if (existing == null)
        {
            existing = new Product
            {
                Id = change.ServerId ?? Guid.NewGuid(),
                ClientId = change.ClientId,
                EntityId = entityId,
                Unit = "pcs"
            };
            _dbContext.Products.Add(existing);
        }

        existing.Name = string.IsNullOrWhiteSpace(payload.Name) ? existing.Name : payload.Name;
        existing.Sku = payload.Sku;
        existing.Unit = string.IsNullOrWhiteSpace(payload.Unit) ? existing.Unit : payload.Unit;
        existing.SalePrice = payload.SalePrice;
        existing.PurchasePrice = payload.PurchasePrice;
        existing.StockQuantity = payload.StockQuantity;
        existing.LowStockThreshold = payload.LowStockThreshold;
        existing.UpdatedAtUtc = change.UpdatedAtUtc;
        existing.SyncVersion = version;
        existing.IsDeleted = change.IsDeleted;
        if (existing.CreatedAtUtc == default)
        {
            existing.CreatedAtUtc = change.UpdatedAtUtc;
        }

        return new SyncAckItem
        {
            ClientId = change.ClientId,
            ServerId = existing.Id,
            SyncVersion = version
        };
    }

    private async Task<SyncAckItem> UpsertSellerAsync(
        Guid entityId,
        SyncChangeItem change,
        long version,
        CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.Deserialize<Seller>(change.PayloadJson) ?? new Seller();
        var existing = await _dbContext.Sellers
            .FirstOrDefaultAsync(s => s.ClientId == change.ClientId, cancellationToken)
            .ConfigureAwait(false);

        if (existing != null && existing.UpdatedAtUtc > change.UpdatedAtUtc)
        {
            return new SyncAckItem
            {
                ClientId = change.ClientId,
                ServerId = existing.Id,
                SyncVersion = existing.SyncVersion
            };
        }

        if (existing == null)
        {
            existing = new Seller
            {
                Id = change.ServerId ?? Guid.NewGuid(),
                ClientId = change.ClientId,
                EntityId = entityId,
                Role = "Seller",
                IsActive = true
            };
            _dbContext.Sellers.Add(existing);
        }

        existing.Name = string.IsNullOrWhiteSpace(payload.Name) ? existing.Name : payload.Name;
        existing.PhoneNumber = payload.PhoneNumber;
        existing.Role = string.IsNullOrWhiteSpace(payload.Role) ? existing.Role : payload.Role;
        existing.IsActive = payload.IsActive;
        existing.UpdatedAtUtc = change.UpdatedAtUtc;
        existing.SyncVersion = version;
        existing.IsDeleted = change.IsDeleted;
        if (existing.CreatedAtUtc == default)
        {
            existing.CreatedAtUtc = change.UpdatedAtUtc;
        }

        return new SyncAckItem
        {
            ClientId = change.ClientId,
            ServerId = existing.Id,
            SyncVersion = version
        };
    }

    private async Task<SyncAckItem> UpsertStockMovementAsync(
        Guid entityId,
        SyncChangeItem change,
        long version,
        CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.Deserialize<StockMovement>(change.PayloadJson) ?? new StockMovement();
        var existing = await _dbContext.StockMovements
            .FirstOrDefaultAsync(m => m.ClientId == change.ClientId, cancellationToken)
            .ConfigureAwait(false);

        if (existing != null && existing.UpdatedAtUtc > change.UpdatedAtUtc)
        {
            return new SyncAckItem
            {
                ClientId = change.ClientId,
                ServerId = existing.Id,
                SyncVersion = existing.SyncVersion
            };
        }

        if (existing == null)
        {
            existing = new StockMovement
            {
                Id = change.ServerId ?? Guid.NewGuid(),
                ClientId = change.ClientId,
                EntityId = entityId
            };
            _dbContext.StockMovements.Add(existing);
        }

        existing.ProductId = payload.ProductId;
        existing.MovementType = payload.MovementType;
        existing.Quantity = payload.Quantity;
        existing.Note = payload.Note;
        existing.MovementDateUtc = payload.MovementDateUtc == default ? change.UpdatedAtUtc : payload.MovementDateUtc;
        existing.UpdatedAtUtc = change.UpdatedAtUtc;
        existing.SyncVersion = version;
        existing.IsDeleted = change.IsDeleted;
        if (existing.CreatedAtUtc == default)
        {
            existing.CreatedAtUtc = change.UpdatedAtUtc;
        }

        return new SyncAckItem
        {
            ClientId = change.ClientId,
            ServerId = existing.Id,
            SyncVersion = version
        };
    }
}
