using Khata.Api.Application.Common;
using Khata.Api.Application.Models;

namespace Khata.Api.Application.Services.Sellers;

public interface ISellerService
{
    Task<ResponseResult<SellerDto>> CreateAsync(CreateSellerRequest request, CancellationToken cancellationToken);
    Task<ResponseResult<IReadOnlyList<SellerDto>>> ListAsync(Guid entityId, CancellationToken cancellationToken);
}
