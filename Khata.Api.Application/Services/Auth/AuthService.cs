using System.Security.Cryptography;
using System.Text;
using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using Khata.Api.Application.Ports;
using Khata.Api.Domain.Constants;

namespace Khata.Api.Application.Services.Auth;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly IEntityRepository _entityRepository;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(
        IAuthRepository authRepository,
        IEntityRepository entityRepository,
        IJwtTokenService jwtTokenService)
    {
        _authRepository = authRepository;
        _entityRepository = entityRepository;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<ResponseResult<SendOtpResponse>> SendOtpAsync(SendOtpRequest request, CancellationToken cancellationToken)
    {
        var otp = AuthConstants.DevOtpCode;
        var expiresAt = DateTime.UtcNow.AddMinutes(AuthConstants.OtpExpiryMinutes);
        await _authRepository.SaveOtpAsync(request.PhoneNumber, Hash(otp), expiresAt, cancellationToken).ConfigureAwait(false);

        return ResponseResult<SendOtpResponse>.Ok(new SendOtpResponse
        {
            Sent = true,
            Message = "OTP sent (dev mode uses 123456).",
            ExpiresInSeconds = AuthConstants.OtpExpiryMinutes * 60
        });
    }

    public async Task<ResponseResult<AuthTokenResponse>> VerifyOtpAsync(VerifyOtpRequest request, CancellationToken cancellationToken)
    {
        var valid = await _authRepository.VerifyOtpAsync(request.PhoneNumber, request.OtpCode, cancellationToken).ConfigureAwait(false);
        if (!valid)
        {
            return ResponseResult<AuthTokenResponse>.Fail("Invalid or expired OTP.");
        }

        await _authRepository.ConsumeOtpAsync(request.PhoneNumber, cancellationToken).ConfigureAwait(false);

        var user = await _authRepository.GetUserByPhoneAsync(request.PhoneNumber, cancellationToken).ConfigureAwait(false);
        if (user is null)
        {
            user = await _authRepository.CreateUserAsync(request.PhoneNumber, request.DisplayName, cancellationToken).ConfigureAwait(false);
        }

        var accessToken = _jwtTokenService.CreateAccessToken(user);
        var refreshToken = _jwtTokenService.CreateRefreshToken();
        var refreshExpiry = DateTime.UtcNow.AddDays(AuthConstants.RefreshTokenExpiryDays);
        await _authRepository.SaveRefreshTokenAsync(user.Id, Hash(refreshToken), refreshExpiry, cancellationToken).ConfigureAwait(false);

        var entities = await _entityRepository.ListByUserAsync(user.Id, cancellationToken).ConfigureAwait(false);

        return ResponseResult<AuthTokenResponse>.Ok(new AuthTokenResponse
        {
            UserId = user.Id,
            PhoneNumber = user.PhoneNumber,
            DisplayName = user.DisplayName,
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            AccessTokenExpiresAtUtc = _jwtTokenService.GetAccessTokenExpiryUtc(),
            Entities = entities
        });
    }

    public async Task<ResponseResult<AuthTokenResponse>> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        var refreshHash = Hash(request.RefreshToken);
        var userId = await _authRepository.ValidateRefreshTokenAsync(refreshHash, cancellationToken).ConfigureAwait(false);
        if (userId is null)
        {
            return ResponseResult<AuthTokenResponse>.Fail("Invalid refresh token.");
        }

        var user = await _authRepository.GetUserByIdAsync(userId.Value, cancellationToken).ConfigureAwait(false);
        if (user is null)
        {
            return ResponseResult<AuthTokenResponse>.Fail("User not found.");
        }

        await _authRepository.RevokeRefreshTokenAsync(refreshHash, cancellationToken).ConfigureAwait(false);

        var entities = await _entityRepository.ListByUserAsync(user.Id, cancellationToken).ConfigureAwait(false);
        var accessToken = _jwtTokenService.CreateAccessToken(user);
        var refreshToken = _jwtTokenService.CreateRefreshToken();
        await _authRepository
            .SaveRefreshTokenAsync(
                user.Id,
                Hash(refreshToken),
                DateTime.UtcNow.AddDays(AuthConstants.RefreshTokenExpiryDays),
                cancellationToken)
            .ConfigureAwait(false);

        return ResponseResult<AuthTokenResponse>.Ok(new AuthTokenResponse
        {
            UserId = user.Id,
            PhoneNumber = user.PhoneNumber,
            DisplayName = user.DisplayName,
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            AccessTokenExpiresAtUtc = _jwtTokenService.GetAccessTokenExpiryUtc(),
            Entities = entities
        });
    }

    private static string Hash(string value)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(bytes);
    }
}
