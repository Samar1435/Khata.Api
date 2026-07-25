using Khata.Api.Application.Common;
using Khata.Api.Application.Models;

namespace Khata.Api.Application.Services.Auth;

public interface IAuthService
{
    Task<ResponseResult<SendOtpResponse>> SendOtpAsync(SendOtpRequest request, CancellationToken cancellationToken);
    Task<ResponseResult<AuthTokenResponse>> VerifyOtpAsync(VerifyOtpRequest request, CancellationToken cancellationToken);
    Task<ResponseResult<AuthTokenResponse>> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken);
}
