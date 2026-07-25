using Khata.Api.Application.Models;
using Khata.Api.Application.Ports;
using Khata.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Khata.Api.Infrastructure.PersistentAdapters.PostgreSQL.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly KhataDbContext _dbContext;
    private readonly SyncVersionAllocator _syncVersionAllocator;

    public ProductRepository(KhataDbContext dbContext, SyncVersionAllocator syncVersionAllocator)
    {
        _dbContext = dbContext;
        _syncVersionAllocator = syncVersionAllocator;
    }

    public async Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var product = new Product
        {
            Id = Guid.NewGuid(),
            ClientId = request.ClientId,
            EntityId = request.EntityId,
            Name = request.Name,
            Sku = request.Sku,
            Unit = request.Unit,
            SalePrice = request.SalePrice,
            PurchasePrice = request.PurchasePrice,
            StockQuantity = request.StockQuantity,
            LowStockThreshold = request.LowStockThreshold,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            SyncVersion = await _syncVersionAllocator.NextAsync(cancellationToken).ConfigureAwait(false),
            IsDeleted = false
        };

        _dbContext.Products.Add(product);
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new ProductDto
        {
            Id = product.Id,
            ClientId = product.ClientId,
            EntityId = product.EntityId,
            Name = product.Name,
            Sku = product.Sku,
            Unit = product.Unit,
            SalePrice = product.SalePrice,
            PurchasePrice = product.PurchasePrice,
            StockQuantity = product.StockQuantity,
            LowStockThreshold = product.LowStockThreshold,
            UpdatedAtUtc = product.UpdatedAtUtc,
            SyncVersion = product.SyncVersion
        };
    }

    public async Task<IReadOnlyList<ProductDto>> ListByEntityAsync(Guid entityId, CancellationToken cancellationToken)
    {
        var list = await _dbContext.Products
            .AsNoTracking()
            .Where(p => p.EntityId == entityId && !p.IsDeleted)
            .OrderBy(p => p.Name)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                ClientId = p.ClientId,
                EntityId = p.EntityId,
                Name = p.Name,
                Sku = p.Sku,
                Unit = p.Unit,
                SalePrice = p.SalePrice,
                PurchasePrice = p.PurchasePrice,
                StockQuantity = p.StockQuantity,
                LowStockThreshold = p.LowStockThreshold,
                UpdatedAtUtc = p.UpdatedAtUtc,
                SyncVersion = p.SyncVersion
            })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return list;
    }
}
