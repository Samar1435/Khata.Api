using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using Khata.Api.Application.Services.Auth;
using MediatR;

namespace Khata.Api.Application.Commands.Auth;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, ResponseResult<AuthTokenResponse>>
{
    private readonly IAuthService _authService;

    public RefreshTokenCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task<ResponseResult<AuthTokenResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        return await _authService.RefreshTokenAsync(request.Request, cancellationToken).ConfigureAwait(false);
    }
}
