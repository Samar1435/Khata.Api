using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using MediatR;

namespace Khata.Api.Application.Queries.Sellers;

public record GetSellersQuery(Guid EntityId) : IRequest<ResponseResult<IReadOnlyList<SellerDto>>>;
