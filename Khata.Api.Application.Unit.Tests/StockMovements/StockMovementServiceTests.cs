using FluentAssertions;
using Khata.Api.Application.Models;
using Khata.Api.Application.Ports;
using Khata.Api.Application.Services.StockMovements;
using Khata.Api.Domain.Enums;
using Moq;

namespace Khata.Api.Application.Unit.Tests.StockMovements;

public class StockMovementServiceTests
{
    [Fact]
    public async Task CreateAsync_ReturnsMovement()
    {
        var repo = new Mock<IStockMovementRepository>();
        var expected = new StockMovementDto
        {
            Id = Guid.NewGuid(),
            ClientId = Guid.NewGuid(),
            EntityId = Guid.NewGuid(),
            ProductId = Guid.NewGuid(),
            MovementType = StockMovementType.In,
            Quantity = 10
        };
        repo.Setup(x => x.CreateAsync(It.IsAny<CreateStockMovementRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var sut = new StockMovementService(repo.Object);
        var result = await sut.CreateAsync(
            new CreateStockMovementRequest
            {
                ClientId = expected.ClientId,
                EntityId = expected.EntityId,
                ProductId = expected.ProductId,
                MovementType = StockMovementType.In,
                Quantity = 10,
                MovementDateUtc = DateTime.UtcNow
            },
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data!.Quantity.Should().Be(10);
    }
}
