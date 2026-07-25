using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using Khata.Api.Application.Services.Products;
using MediatR;

namespace Khata.Api.Application.Commands.Products;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ResponseResult<ProductDto>>
{
    private readonly IProductService _productService;

    public CreateProductCommandHandler(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<ResponseResult<ProductDto>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        return await _productService.CreateAsync(request.Request, cancellationToken).ConfigureAwait(false);
    }
}
