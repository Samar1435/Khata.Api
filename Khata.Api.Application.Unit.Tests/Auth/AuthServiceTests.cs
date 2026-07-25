using FluentAssertions;
using Khata.Api.Application.Models;
using Khata.Api.Application.Ports;
using Khata.Api.Application.Services.Auth;
using Khata.Api.Domain.Entities;
using Moq;

namespace Khata.Api.Application.Unit.Tests.Auth;

public class AuthServiceTests
{
    [Fact]
    public async Task SendOtpAsync_ReturnsSuccess()
    {
        var authRepo = new Mock<IAuthRepository>();
        var entityRepo = new Mock<IEntityRepository>();
        var jwt = new Mock<IJwtTokenService>();
        authRepo
            .Setup(x => x.SaveOtpAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var sut = new AuthService(authRepo.Object, entityRepo.Object, jwt.Object);
        var result = await sut.SendOtpAsync(new SendOtpRequest { PhoneNumber = "9876543210" }, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Sent.Should().BeTrue();
    }

    [Fact]
    public async Task VerifyOtpAsync_InvalidOtp_Fails()
    {
        var authRepo = new Mock<IAuthRepository>();
        var entityRepo = new Mock<IEntityRepository>();
        var jwt = new Mock<IJwtTokenService>();
        authRepo
            .Setup(x => x.VerifyOtpAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var sut = new AuthService(authRepo.Object, entityRepo.Object, jwt.Object);
        var result = await sut.VerifyOtpAsync(new VerifyOtpRequest { PhoneNumber = "9876543210", OtpCode = "000000" }, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task VerifyOtpAsync_ValidOtp_ReturnsTokens()
    {
        var authRepo = new Mock<IAuthRepository>();
        var entityRepo = new Mock<IEntityRepository>();
        var jwt = new Mock<IJwtTokenService>();
        var user = new User { Id = Guid.NewGuid(), PhoneNumber = "9876543210", DisplayName = "Test" };

        authRepo.Setup(x => x.VerifyOtpAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        authRepo.Setup(x => x.ConsumeOtpAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        authRepo.Setup(x => x.GetUserByPhoneAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(user);
        authRepo.Setup(x => x.SaveRefreshTokenAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        entityRepo.Setup(x => x.ListByUserAsync(user.Id, It.IsAny<CancellationToken>())).ReturnsAsync(Array.Empty<EntityDto>());
        jwt.Setup(x => x.CreateAccessToken(user)).Returns("access");
        jwt.Setup(x => x.CreateRefreshToken()).Returns("refresh");
        jwt.Setup(x => x.GetAccessTokenExpiryUtc()).Returns(DateTime.UtcNow.AddHours(1));

        var sut = new AuthService(authRepo.Object, entityRepo.Object, jwt.Object);
        var result = await sut.VerifyOtpAsync(new VerifyOtpRequest { PhoneNumber = "9876543210", OtpCode = "123456" }, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data!.AccessToken.Should().Be("access");
        result.Data.RefreshToken.Should().Be("refresh");
    }
}
