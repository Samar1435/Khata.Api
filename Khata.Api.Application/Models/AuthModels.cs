namespace Khata.Api.Application.Models;

public class SendOtpRequest
{
    public string PhoneNumber { get; set; } = string.Empty;
}

public class SendOtpResponse
{
    public bool Sent { get; set; }
    public string Message { get; set; } = string.Empty;
    public int ExpiresInSeconds { get; set; }
}

public class VerifyOtpRequest
{
    public string PhoneNumber { get; set; } = string.Empty;
    public string OtpCode { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
}

public class AuthTokenResponse
{
    public Guid UserId { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime AccessTokenExpiresAtUtc { get; set; }
    public IReadOnlyList<EntityDto> Entities { get; set; } = Array.Empty<EntityDto>();
}

public class RefreshTokenRequest
{
    public string RefreshToken { get; set; } = string.Empty;
}
