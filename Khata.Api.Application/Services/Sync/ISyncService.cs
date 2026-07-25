using Khata.Api.Application.Common;
using Khata.Api.Application.Models;

namespace Khata.Api.Application.Services.Sync;

public interface ISyncService
{
    Task<ResponseResult<SyncPushResponse>> PushAsync(Guid userId, SyncPushRequest request, CancellationToken cancellationToken);
    Task<ResponseResult<SyncPullResponse>> PullAsync(Guid userId, Guid entityId, long sinceCursor, CancellationToken cancellationToken);
}
