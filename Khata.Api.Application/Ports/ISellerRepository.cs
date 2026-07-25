using Khata.Api.Application.Models;

namespace Khata.Api.Application.Ports;

public interface ISellerRepository
{
    Task<SellerDto> CreateAsync(CreateSellerRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<SellerDto>> ListByEntityAsync(Guid entityId, CancellationToken cancellationToken);
}
