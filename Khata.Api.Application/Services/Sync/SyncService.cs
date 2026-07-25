using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using Khata.Api.Application.Ports;

namespace Khata.Api.Application.Services.Sync;

public class SyncService : ISyncService
{
    private readonly ISyncRepository _syncRepository;

    public SyncService(ISyncRepository syncRepository)
    {
        _syncRepository = syncRepository;
    }

    public async Task<ResponseResult<SyncPushResponse>> PushAsync(Guid userId, SyncPushRequest request, CancellationToken cancellationToken)
    {
        var result = await _syncRepository.PushAsync(userId, request, cancellationToken).ConfigureAwait(false);
        return ResponseResult<SyncPushResponse>.Ok(result);
    }

    public async Task<ResponseResult<SyncPullResponse>> PullAsync(Guid userId, Guid entityId, long sinceCursor, CancellationToken cancellationToken)
    {
        var result = await _syncRepository.PullAsync(userId, entityId, sinceCursor, cancellationToken).ConfigureAwait(false);
        return ResponseResult<SyncPullResponse>.Ok(result);
    }
}
