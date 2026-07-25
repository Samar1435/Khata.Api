using Khata.Api.Domain.Entities;

namespace Khata.Api.Application.Ports;

public interface IAuthRepository
{
    Task SaveOtpAsync(string phoneNumber, string otpHash, DateTime expiresAtUtc, CancellationToken cancellationToken);
    Task<bool> VerifyOtpAsync(string phoneNumber, string otpCode, CancellationToken cancellationToken);
    Task ConsumeOtpAsync(string phoneNumber, CancellationToken cancellationToken);
    Task<User?> GetUserByPhoneAsync(string phoneNumber, CancellationToken cancellationToken);
    Task<User?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken);
    Task<User> CreateUserAsync(string phoneNumber, string? displayName, CancellationToken cancellationToken);
    Task SaveRefreshTokenAsync(Guid userId, string refreshTokenHash, DateTime expiresAtUtc, CancellationToken cancellationToken);
    Task<Guid?> ValidateRefreshTokenAsync(string refreshTokenHash, CancellationToken cancellationToken);
    Task RevokeRefreshTokenAsync(string refreshTokenHash, CancellationToken cancellationToken);
}
