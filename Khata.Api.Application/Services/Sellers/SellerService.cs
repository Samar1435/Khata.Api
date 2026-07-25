using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using Khata.Api.Application.Ports;

namespace Khata.Api.Application.Services.Sellers;

public class SellerService : ISellerService
{
    private readonly ISellerRepository _sellerRepository;

    public SellerService(ISellerRepository sellerRepository)
    {
        _sellerRepository = sellerRepository;
    }

    public async Task<ResponseResult<SellerDto>> CreateAsync(CreateSellerRequest request, CancellationToken cancellationToken)
    {
        var seller = await _sellerRepository.CreateAsync(request, cancellationToken).ConfigureAwait(false);
        return ResponseResult<SellerDto>.Ok(seller);
    }

    public async Task<ResponseResult<IReadOnlyList<SellerDto>>> ListAsync(Guid entityId, CancellationToken cancellationToken)
    {
        var list = await _sellerRepository.ListByEntityAsync(entityId, cancellationToken).ConfigureAwait(false);
        return ResponseResult<IReadOnlyList<SellerDto>>.Ok(list);
    }
}
