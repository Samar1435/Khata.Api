using Khata.Api.Application.Commands.Auth;
using Khata.Api.Application.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Khata.Api.WebApi.Controllers;

[Route("api/v1/auth")]
public class AuthController : BaseApiController
{
    public AuthController(IMediator mediator)
        : base(mediator)
    {
    }

    [AllowAnonymous]
    [HttpPost("send-otp")]
    public async Task<IActionResult> SendOtp([FromBody] SendOtpRequest request, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new SendOtpCommand(request), cancellationToken);
        return ResponseHandler(result);
    }

    [AllowAnonymous]
    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest request, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new VerifyOtpCommand(request), cancellationToken);
        return ResponseHandler(result);
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new RefreshTokenCommand(request), cancellationToken);
        return ResponseHandler(result);
    }
}
