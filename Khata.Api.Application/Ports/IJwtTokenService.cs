using Khata.Api.Domain.Entities;

namespace Khata.Api.Application.Ports;

public interface IJwtTokenService
{
    string CreateAccessToken(User user);
    string CreateRefreshToken();
    DateTime GetAccessTokenExpiryUtc();
}
