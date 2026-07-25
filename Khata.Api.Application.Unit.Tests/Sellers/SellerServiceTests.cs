using FluentAssertions;
using Khata.Api.Application.Models;
using Khata.Api.Application.Ports;
using Khata.Api.Application.Services.Sellers;
using Moq;

namespace Khata.Api.Application.Unit.Tests.Sellers;

public class SellerServiceTests
{
    [Fact]
    public async Task CreateAsync_ReturnsCreatedSeller()
    {
        var repo = new Mock<ISellerRepository>();
        var expected = new SellerDto
        {
            Id = Guid.NewGuid(),
            ClientId = Guid.NewGuid(),
            EntityId = Guid.NewGuid(),
            Name = "Ravi",
            Role = "Seller",
            IsActive = true
        };
        repo.Setup(x => x.CreateAsync(It.IsAny<CreateSellerRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var sut = new SellerService(repo.Object);
        var result = await sut.CreateAsync(
            new CreateSellerRequest
            {
                ClientId = expected.ClientId,
                EntityId = expected.EntityId,
                Name = "Ravi",
                Role = "Seller",
                IsActive = true
            },
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data!.Name.Should().Be("Ravi");
    }

    [Fact]
    public async Task ListAsync_ReturnsSellers()
    {
        var repo = new Mock<ISellerRepository>();
        var entityId = Guid.NewGuid();
        repo.Setup(x => x.ListByEntityAsync(entityId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<SellerDto>
            {
                new SellerDto { Id = Guid.NewGuid(), EntityId = entityId, Name = "A", Role = "Seller", IsActive = true }
            });

        var sut = new SellerService(repo.Object);
        var result = await sut.ListAsync(entityId, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data.Should().HaveCount(1);
    }
}
