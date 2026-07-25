using Khata.Api.Application.Common;
using Khata.Api.Application.Models;

namespace Khata.Api.Application.Services.Products;

public interface IProductService
{
    Task<ResponseResult<ProductDto>> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken);
    Task<ResponseResult<IReadOnlyList<ProductDto>>> ListAsync(Guid entityId, CancellationToken cancellationToken);
}
