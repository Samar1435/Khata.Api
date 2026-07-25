using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using MediatR;

namespace Khata.Api.Application.Commands.Parties;

public record CreatePartyCommand(CreatePartyRequest Request) : IRequest<ResponseResult<PartyDto>>;
