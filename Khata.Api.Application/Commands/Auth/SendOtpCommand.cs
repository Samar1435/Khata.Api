using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using MediatR;

namespace Khata.Api.Application.Commands.Auth;

public record SendOtpCommand(SendOtpRequest Request) : IRequest<ResponseResult<SendOtpResponse>>;
