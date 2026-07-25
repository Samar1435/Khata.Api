using Khata.Api.Application.Models;
using Khata.Api.Application.Ports;
using Khata.Api.Domain.Entities;
using Khata.Api.Domain.Enums;
using Khata.Api.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Khata.Api.Infrastructure.PersistentAdapters.PostgreSQL.Repositories;

public class StockMovementRepository : IStockMovementRepository
{
    private readonly KhataDbContext _dbContext;
    private readonly SyncVersionAllocator _syncVersionAllocator;

    public StockMovementRepository(KhataDbContext dbContext, SyncVersionAllocator syncVersionAllocator)
    {
        _dbContext = dbContext;
        _syncVersionAllocator = syncVersionAllocator;
    }

    public async Task<StockMovementDto> CreateAsync(CreateStockMovementRequest request, CancellationToken cancellationToken)
    {
        var useTransaction = _dbContext.Database.IsRelational();
        Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction? transaction = null;
        if (useTransaction)
        {
            transaction = await _dbContext.Database
                .BeginTransactionAsync(cancellationToken)
                .ConfigureAwait(false);
        }

        try
        {
            var product = await _dbContext.Products
                .FirstOrDefaultAsync(
                    p => p.Id == request.ProductId && p.EntityId == request.EntityId && !p.IsDeleted,
                    cancellationToken)
                .ConfigureAwait(false);

            if (product == null)
            {
                throw new NotFoundException("Product not found for stock movement.");
            }

            var now = DateTime.UtcNow;
            var movement = new StockMovement
            {
                Id = Guid.NewGuid(),
                ClientId = request.ClientId,
                EntityId = request.EntityId,
                ProductId = request.ProductId,
                MovementType = request.MovementType,
                Quantity = request.Quantity,
                Note = request.Note,
                MovementDateUtc = request.MovementDateUtc == default ? now : request.MovementDateUtc,
                CreatedAtUtc = now,
                UpdatedAtUtc = now,
                SyncVersion = await _syncVersionAllocator.NextAsync(cancellationToken).ConfigureAwait(false),
                IsDeleted = false
            };

            ApplyStockDelta(product, request.MovementType, request.Quantity);
            product.UpdatedAtUtc = now;
            product.SyncVersion = await _syncVersionAllocator.NextAsync(cancellationToken).ConfigureAwait(false);

            _dbContext.StockMovements.Add(movement);
            await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            if (transaction != null)
            {
                await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            }

            return Map(movement);
        }
        finally
        {
            if (transaction != null)
            {
                await transaction.DisposeAsync().ConfigureAwait(false);
            }
        }
    }

    public async Task<IReadOnlyList<StockMovementDto>> ListByProductAsync(
        Guid entityId,
        Guid productId,
        CancellationToken cancellationToken)
    {
        var list = await _dbContext.StockMovements
            .AsNoTracking()
            .Where(m => m.EntityId == entityId && m.ProductId == productId && !m.IsDeleted)
            .OrderByDescending(m => m.MovementDateUtc)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return list.Select(Map).ToList();
    }

    private static void ApplyStockDelta(Product product, StockMovementType movementType, decimal quantity)
    {
        if (movementType == StockMovementType.In)
        {
            product.StockQuantity += quantity;
            return;
        }

        if (movementType == StockMovementType.Out)
        {
            product.StockQuantity -= quantity;
            return;
        }

        product.StockQuantity = quantity;
    }

    private static StockMovementDto Map(StockMovement movement)
    {
        return new StockMovementDto
        {
            Id = movement.Id,
            ClientId = movement.ClientId,
            EntityId = movement.EntityId,
            ProductId = movement.ProductId,
            MovementType = movement.MovementType,
            Quantity = movement.Quantity,
            Note = movement.Note,
            MovementDateUtc = movement.MovementDateUtc,
            UpdatedAtUtc = movement.UpdatedAtUtc,
            SyncVersion = movement.SyncVersion
        };
    }
}
