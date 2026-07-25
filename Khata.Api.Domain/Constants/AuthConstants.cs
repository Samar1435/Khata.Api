namespace Khata.Api.Domain.Constants;

public static class AuthConstants
{
    public const int OtpLength = 6;
    public const int OtpExpiryMinutes = 5;
    public const int AccessTokenExpiryMinutes = 60;
    public const int RefreshTokenExpiryDays = 30;
    public const string DevOtpCode = "123456";
}
