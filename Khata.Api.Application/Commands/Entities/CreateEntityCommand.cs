using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using MediatR;

namespace Khata.Api.Application.Commands.Entities;

public record CreateEntityCommand(Guid UserId, CreateEntityRequest Request) : IRequest<ResponseResult<EntityDto>>;
