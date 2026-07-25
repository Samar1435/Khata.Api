using Khata.Api.Application.Models;

namespace Khata.Api.Application.Ports;

public interface ISyncRepository
{
    Task<SyncPushResponse> PushAsync(Guid userId, SyncPushRequest request, CancellationToken cancellationToken);
    Task<SyncPullResponse> PullAsync(Guid userId, Guid entityId, long sinceCursor, CancellationToken cancellationToken);
}
