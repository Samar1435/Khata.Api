using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using MediatR;

namespace Khata.Api.Application.Queries.Entries;

public record GetLedgerEntriesQuery(Guid EntityId, Guid PartyId) : IRequest<ResponseResult<IReadOnlyList<LedgerEntryDto>>>;
