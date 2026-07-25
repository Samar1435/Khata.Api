using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using Khata.Api.Application.Services.Sync;
using MediatR;

namespace Khata.Api.Application.Queries.Sync;

public class PullSyncQueryHandler : IRequestHandler<PullSyncQuery, ResponseResult<SyncPullResponse>>
{
    private readonly ISyncService _syncService;

    public PullSyncQueryHandler(ISyncService syncService)
    {
        _syncService = syncService;
    }

    public async Task<ResponseResult<SyncPullResponse>> Handle(PullSyncQuery request, CancellationToken cancellationToken)
    {
        return await _syncService.PullAsync(request.UserId, request.EntityId, request.SinceCursor, cancellationToken).ConfigureAwait(false);
    }
}
