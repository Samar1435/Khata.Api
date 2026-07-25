using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using MediatR;

namespace Khata.Api.Application.Queries.Entities;

public record GetEntitiesQuery(Guid UserId) : IRequest<ResponseResult<IReadOnlyList<EntityDto>>>;
