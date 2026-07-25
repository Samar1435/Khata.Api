using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using MediatR;

namespace Khata.Api.Application.Commands.Entries;

public record CreateLedgerEntryCommand(CreateLedgerEntryRequest Request) : IRequest<ResponseResult<LedgerEntryDto>>;
