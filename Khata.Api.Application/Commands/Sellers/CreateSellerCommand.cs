using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using MediatR;

namespace Khata.Api.Application.Commands.Sellers;

public record CreateSellerCommand(CreateSellerRequest Request) : IRequest<ResponseResult<SellerDto>>;
