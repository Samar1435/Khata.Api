using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using MediatR;

namespace Khata.Api.Application.Queries.Sync;

public record PullSyncQuery(Guid UserId, Guid EntityId, long SinceCursor) : IRequest<ResponseResult<SyncPullResponse>>;
