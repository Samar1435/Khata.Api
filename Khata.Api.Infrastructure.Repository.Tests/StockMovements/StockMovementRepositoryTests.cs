using FluentAssertions;
using Khata.Api.Application.Models;
using Khata.Api.Domain.Entities;
using Khata.Api.Domain.Enums;
using Khata.Api.Infrastructure.PersistentAdapters.PostgreSQL;
using Khata.Api.Infrastructure.PersistentAdapters.PostgreSQL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Khata.Api.Infrastructure.Repository.Tests.StockMovements;

public class StockMovementRepositoryTests
{
    [Fact]
    public async Task CreateAsync_IncrementsProductStock_OnIn()
    {
        await using var db = CreateDbContext();
        var entityId = Guid.NewGuid();
        var product = new Product
        {
            Id = Guid.NewGuid(),
            ClientId = Guid.NewGuid(),
            EntityId = entityId,
            Name = "Rice",
            Unit = "kg",
            StockQuantity = 5,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
            SyncVersion = 1
        };
        db.Products.Add(product);
        await db.SaveChangesAsync();

        var repo = new StockMovementRepository(db, new SyncVersionAllocator(db));
        await repo.CreateAsync(
            new CreateStockMovementRequest
            {
                ClientId = Guid.NewGuid(),
                EntityId = entityId,
                ProductId = product.Id,
                MovementType = StockMovementType.In,
                Quantity = 3,
                MovementDateUtc = DateTime.UtcNow
            },
            CancellationToken.None);

        var updated = await db.Products.SingleAsync(p => p.Id == product.Id);
        updated.StockQuantity.Should().Be(8);
    }

    private static KhataDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<KhataDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new KhataDbContext(options);
        db.SyncCounters.Add(new SyncCounter { Id = 1, Value = 0 });
        db.SaveChanges();
        return db;
    }
}
