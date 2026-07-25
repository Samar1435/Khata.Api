using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using Khata.Api.Application.Services.Sellers;
using MediatR;

namespace Khata.Api.Application.Queries.Sellers;

public class GetSellersQueryHandler : IRequestHandler<GetSellersQuery, ResponseResult<IReadOnlyList<SellerDto>>>
{
    private readonly ISellerService _sellerService;

    public GetSellersQueryHandler(ISellerService sellerService)
    {
        _sellerService = sellerService;
    }

    public async Task<ResponseResult<IReadOnlyList<SellerDto>>> Handle(GetSellersQuery request, CancellationToken cancellationToken)
    {
        return await _sellerService.ListAsync(request.EntityId, cancellationToken).ConfigureAwait(false);
    }
}
