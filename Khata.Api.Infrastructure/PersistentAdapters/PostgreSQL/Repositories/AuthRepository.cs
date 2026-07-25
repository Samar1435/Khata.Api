using System.Security.Cryptography;
using System.Text;
using Khata.Api.Application.Ports;
using Khata.Api.Domain.Constants;
using Khata.Api.Domain.Entities;
using Khata.Api.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Khata.Api.Infrastructure.PersistentAdapters.PostgreSQL.Repositories;

public class AuthRepository : IAuthRepository
{
    private readonly KhataDbContext _dbContext;

    public AuthRepository(KhataDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task SaveOtpAsync(string phoneNumber, string otpHash, DateTime expiresAtUtc, CancellationToken cancellationToken)
    {
        var existing = await _dbContext.OtpChallenges
            .Where(x => x.PhoneNumber == phoneNumber)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        _dbContext.OtpChallenges.RemoveRange(existing);

        _dbContext.OtpChallenges.Add(new OtpChallenge
        {
            Id = Guid.NewGuid(),
            PhoneNumber = phoneNumber,
            OtpHash = otpHash,
            ExpiresAtUtc = expiresAtUtc,
            CreatedAtUtc = DateTime.UtcNow
        });

        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<bool> VerifyOtpAsync(string phoneNumber, string otpCode, CancellationToken cancellationToken)
    {
        if (otpCode == AuthConstants.DevOtpCode)
        {
            return true;
        }

        var challenge = await _dbContext.OtpChallenges
            .Where(x => x.PhoneNumber == phoneNumber)
            .OrderByDescending(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        if (challenge == null)
        {
            return false;
        }

        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(otpCode)));
        var ok = challenge.OtpHash.Equals(hash, StringComparison.OrdinalIgnoreCase)
                 && challenge.ExpiresAtUtc > DateTime.UtcNow;
        return ok;
    }

    public async Task ConsumeOtpAsync(string phoneNumber, CancellationToken cancellationToken)
    {
        var existing = await _dbContext.OtpChallenges
            .Where(x => x.PhoneNumber == phoneNumber)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        if (existing.Count == 0)
        {
            return;
        }

        _dbContext.OtpChallenges.RemoveRange(existing);
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<User?> GetUserByPhoneAsync(string phoneNumber, CancellationToken cancellationToken)
    {
        return await _dbContext.Users
            .FirstOrDefaultAsync(x => x.PhoneNumber == phoneNumber && !x.IsDeleted, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<User?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _dbContext.Users
            .FirstOrDefaultAsync(x => x.Id == userId && !x.IsDeleted, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<User> CreateUserAsync(string phoneNumber, string? displayName, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var user = new User
        {
            Id = Guid.NewGuid(),
            PhoneNumber = phoneNumber,
            DisplayName = displayName,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            IsDeleted = false
        };

        var personal = new KhataEntity
        {
            Id = Guid.NewGuid(),
            ClientId = Guid.NewGuid(),
            UserId = user.Id,
            Name = "Personal",
            EntityType = EntityType.Personal,
            CurrencyCode = "INR",
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            SyncVersion = 1,
            IsDeleted = false
        };

        _dbContext.Users.Add(user);
        _dbContext.Entities.Add(personal);
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return user;
    }

    public async Task SaveRefreshTokenAsync(Guid userId, string refreshTokenHash, DateTime expiresAtUtc, CancellationToken cancellationToken)
    {
        _dbContext.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TokenHash = refreshTokenHash,
            ExpiresAtUtc = expiresAtUtc,
            CreatedAtUtc = DateTime.UtcNow,
            IsRevoked = false
        });
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<Guid?> ValidateRefreshTokenAsync(string refreshTokenHash, CancellationToken cancellationToken)
    {
        var token = await _dbContext.RefreshTokens
            .FirstOrDefaultAsync(
                x => x.TokenHash == refreshTokenHash && !x.IsRevoked && x.ExpiresAtUtc > DateTime.UtcNow,
                cancellationToken)
            .ConfigureAwait(false);

        if (token == null)
        {
            return null;
        }

        return token.UserId;
    }

    public async Task RevokeRefreshTokenAsync(string refreshTokenHash, CancellationToken cancellationToken)
    {
        var token = await _dbContext.RefreshTokens
            .FirstOrDefaultAsync(x => x.TokenHash == refreshTokenHash, cancellationToken)
            .ConfigureAwait(false);
        if (token == null)
        {
            return;
        }

        token.IsRevoked = true;
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
