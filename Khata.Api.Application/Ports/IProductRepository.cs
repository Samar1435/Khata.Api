using Khata.Api.Application.Models;

namespace Khata.Api.Application.Ports;

public interface IProductRepository
{
    Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<ProductDto>> ListByEntityAsync(Guid entityId, CancellationToken cancellationToken);
}
