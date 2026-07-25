using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using Khata.Api.Application.Ports;

namespace Khata.Api.Application.Services.Products;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ResponseResult<ProductDto>> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.CreateAsync(request, cancellationToken).ConfigureAwait(false);
        return ResponseResult<ProductDto>.Ok(product);
    }

    public async Task<ResponseResult<IReadOnlyList<ProductDto>>> ListAsync(Guid entityId, CancellationToken cancellationToken)
    {
        var list = await _productRepository.ListByEntityAsync(entityId, cancellationToken).ConfigureAwait(false);
        return ResponseResult<IReadOnlyList<ProductDto>>.Ok(list);
    }
}
