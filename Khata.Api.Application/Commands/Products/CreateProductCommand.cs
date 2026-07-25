using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using MediatR;

namespace Khata.Api.Application.Commands.Products;

public record CreateProductCommand(CreateProductRequest Request) : IRequest<ResponseResult<ProductDto>>;
