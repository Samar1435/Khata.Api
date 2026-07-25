namespace Khata.Api.Infrastructure.Auth;

public class JwtOptions
{
    public string Issuer { get; set; } = "Khata.Api";
    public string Audience { get; set; } = "Khata.Mobile";
    public string SigningKey { get; set; } = "CHANGE_ME_TO_A_LONG_SECRET_KEY_AT_LEAST_32_CHARS";
}
