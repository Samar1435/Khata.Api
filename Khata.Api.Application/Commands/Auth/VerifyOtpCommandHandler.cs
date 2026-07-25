using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using Khata.Api.Application.Services.Auth;
using MediatR;

namespace Khata.Api.Application.Commands.Auth;

public class VerifyOtpCommandHandler : IRequestHandler<VerifyOtpCommand, ResponseResult<AuthTokenResponse>>
{
    private readonly IAuthService _authService;

    public VerifyOtpCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task<ResponseResult<AuthTokenResponse>> Handle(VerifyOtpCommand request, CancellationToken cancellationToken)
    {
        return await _authService.VerifyOtpAsync(request.Request, cancellationToken).ConfigureAwait(false);
    }
}
