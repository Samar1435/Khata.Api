using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using MediatR;

namespace Khata.Api.Application.Queries.Parties;

public record GetPartiesQuery(Guid EntityId) : IRequest<ResponseResult<IReadOnlyList<PartyDto>>>;
