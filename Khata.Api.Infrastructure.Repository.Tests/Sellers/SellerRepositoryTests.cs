using FluentAssertions;
using Khata.Api.Application.Models;
using Khata.Api.Domain.Entities;
using Khata.Api.Infrastructure.PersistentAdapters.PostgreSQL;
using Khata.Api.Infrastructure.PersistentAdapters.PostgreSQL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Khata.Api.Infrastructure.Repository.Tests.Sellers;

public class SellerRepositoryTests
{
    [Fact]
    public async Task CreateAsync_PersistsSeller()
    {
        await using var db = CreateDbContext();
        var repo = new SellerRepository(db, new SyncVersionAllocator(db));
        var entityId = Guid.NewGuid();

        var created = await repo.CreateAsync(
            new CreateSellerRequest
            {
                ClientId = Guid.NewGuid(),
                EntityId = entityId,
                Name = "Meena",
                Role = "Cashier",
                IsActive = true
            },
            CancellationToken.None);

        created.Name.Should().Be("Meena");
        var list = await repo.ListByEntityAsync(entityId, CancellationToken.None);
        list.Should().ContainSingle(s => s.Id == created.Id);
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
