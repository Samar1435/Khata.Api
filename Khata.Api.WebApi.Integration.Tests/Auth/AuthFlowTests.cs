using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Khata.Api.WebApi.Integration.Tests.Fixtures;

namespace Khata.Api.WebApi.Integration.Tests.Auth;

public class AuthFlowTests : IClassFixture<KhataWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthFlowTests(KhataWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task SendAndVerifyOtp_ReturnsTokens()
    {
        var phone = "9000011122";
        var send = await _client.PostAsJsonAsync("/api/v1/auth/send-otp", new { phoneNumber = phone });
        send.StatusCode.Should().Be(HttpStatusCode.OK);

        var verify = await _client.PostAsJsonAsync("/api/v1/auth/verify-otp", new
        {
            phoneNumber = phone,
            otpCode = "123456",
            displayName = "Integration"
        });
        verify.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await verify.Content.ReadFromJsonAsync<AuthEnvelope>();
        body.Should().NotBeNull();
        body!.IsSuccess.Should().BeTrue();
        body.Data!.AccessToken.Should().NotBeNullOrWhiteSpace();
        body.Data.Entities.Should().NotBeEmpty();
    }

    private sealed class AuthEnvelope
    {
        public bool IsSuccess { get; set; }
        public AuthData? Data { get; set; }
    }

    private sealed class AuthData
    {
        public string AccessToken { get; set; } = string.Empty;
        public List<EntityItem> Entities { get; set; } = new();
    }

    private sealed class EntityItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
