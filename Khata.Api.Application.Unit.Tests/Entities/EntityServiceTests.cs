using FluentAssertions;
using Khata.Api.Application.Models;
using Khata.Api.Application.Ports;
using Khata.Api.Application.Services.Entities;
using Khata.Api.Domain.Entities;
using Khata.Api.Domain.Enums;
using Moq;

namespace Khata.Api.Application.Unit.Tests.Entities;

public class EntityServiceTests
{
    [Fact]
    public async Task CreateAsync_ReturnsEntityDto()
    {
        var repo = new Mock<IEntityRepository>();
        var userId = Guid.NewGuid();
        var request = new CreateEntityRequest
        {
            ClientId = Guid.NewGuid(),
            Name = "Shop",
            EntityType = EntityType.Business,
            CurrencyCode = "INR"
        };
        repo.Setup(x => x.CreateAsync(userId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new KhataEntity
            {
                Id = Guid.NewGuid(),
                ClientId = request.ClientId,
                UserId = userId,
                Name = request.Name,
                EntityType = request.EntityType,
                CurrencyCode = request.CurrencyCode,
                UpdatedAtUtc = DateTime.UtcNow,
                SyncVersion = 1
            });

        var sut = new EntityService(repo.Object);
        var result = await sut.CreateAsync(userId, request, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data!.Name.Should().Be("Shop");
    }
}
