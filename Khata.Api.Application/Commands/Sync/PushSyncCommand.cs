using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using MediatR;

namespace Khata.Api.Application.Commands.Sync;

public record PushSyncCommand(Guid UserId, SyncPushRequest Request) : IRequest<ResponseResult<SyncPushResponse>>;
