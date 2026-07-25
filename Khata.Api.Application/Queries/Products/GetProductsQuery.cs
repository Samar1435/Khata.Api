using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using MediatR;

namespace Khata.Api.Application.Queries.Products;

public record GetProductsQuery(Guid EntityId) : IRequest<ResponseResult<IReadOnlyList<ProductDto>>>;
