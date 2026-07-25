using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using Khata.Api.Application.Services.Sync;
using MediatR;

namespace Khata.Api.Application.Commands.Sync;

public class PushSyncCommandHandler : IRequestHandler<PushSyncCommand, ResponseResult<SyncPushResponse>>
{
    private readonly ISyncService _syncService;

    public PushSyncCommandHandler(ISyncService syncService)
    {
        _syncService = syncService;
    }

    public async Task<ResponseResult<SyncPushResponse>> Handle(PushSyncCommand request, CancellationToken cancellationToken)
    {
        return await _syncService.PushAsync(request.UserId, request.Request, cancellationToken).ConfigureAwait(false);
    }
}
