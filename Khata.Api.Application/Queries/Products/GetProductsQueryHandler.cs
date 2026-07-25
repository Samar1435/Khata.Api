using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using Khata.Api.Application.Services.Products;
using MediatR;

namespace Khata.Api.Application.Queries.Products;

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, ResponseResult<IReadOnlyList<ProductDto>>>
{
    private readonly IProductService _productService;

    public GetProductsQueryHandler(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<ResponseResult<IReadOnlyList<ProductDto>>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        return await _productService.ListAsync(request.EntityId, cancellationToken).ConfigureAwait(false);
    }
}
