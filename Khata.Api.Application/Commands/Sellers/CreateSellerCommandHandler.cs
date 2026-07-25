using Khata.Api.Application.Common;
using Khata.Api.Application.Models;
using Khata.Api.Application.Services.Sellers;
using MediatR;

namespace Khata.Api.Application.Commands.Sellers;

public class CreateSellerCommandHandler : IRequestHandler<CreateSellerCommand, ResponseResult<SellerDto>>
{
    private readonly ISellerService _sellerService;

    public CreateSellerCommandHandler(ISellerService sellerService)
    {
        _sellerService = sellerService;
    }

    public async Task<ResponseResult<SellerDto>> Handle(CreateSellerCommand request, CancellationToken cancellationToken)
    {
        return await _sellerService.CreateAsync(request.Request, cancellationToken).ConfigureAwait(false);
    }
}
