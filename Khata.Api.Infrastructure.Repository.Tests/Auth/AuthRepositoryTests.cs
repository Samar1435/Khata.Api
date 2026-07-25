using Khata.Api.Infrastructure.PersistentAdapters.PostgreSQL;
using Khata.Api.Infrastructure.PersistentAdapters.PostgreSQL.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace Khata.Api.Infrastructure.Repository.Tests.Auth;

public class AuthRepositoryTests
{
    [Fact]
    public async Task CreateUserAsync_CreatesUserAndPersonalEntity()
    {
        await using var dbContext = CreateDbContext();
        var repository = new AuthRepository(dbContext);

        var user = await repository.CreateUserAsync("+919999999999", "Test User", CancellationToken.None);

        user.PhoneNumber.Should().Be("+919999999999");
        var entities = await dbContext.Entities.Where(e => e.UserId == user.Id).ToListAsync();
        entities.Should().ContainSingle();
        entities[0].Name.Should().Be("Personal");
    }

    [Fact]
    public async Task VerifyOtpAsync_AcceptsDevOtp()
    {
        await using var dbContext = CreateDbContext();
        var repository = new AuthRepository(dbContext);

        var ok = await repository.VerifyOtpAsync("+919999999999", "123456", CancellationToken.None);

        ok.Should().BeTrue();
    }

    private static KhataDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<KhataDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var dbContext = new KhataDbContext(options);
        dbContext.SyncCounters.Add(new Khata.Api.Domain.Entities.SyncCounter { Id = 1, Value = 0 });
        dbContext.SaveChanges();
        return dbContext;
    }
}
