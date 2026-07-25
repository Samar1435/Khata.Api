using Khata.Api.Application.Commands.Products;
using Khata.Api.Application.Models;
using Khata.Api.Application.Queries.Products;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Khata.Api.WebApi.Controllers;

[Authorize]
[Route("api/v1/entities/{entityId:guid}/products")]
public class ProductsController : BaseApiController
{
    public ProductsController(IMediator mediator)
        : base(mediator)
    {
    }

    [HttpGet]
    public async Task<IActionResult> List(Guid entityId, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetProductsQuery(entityId), cancellationToken);
        return ResponseHandler(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Guid entityId, [FromBody] CreateProductRequest request, CancellationToken cancellationToken)
    {
        request.EntityId = entityId;
        var result = await Mediator.Send(new CreateProductCommand(request), cancellationToken);
        return ResponseHandler(result);
    }
}
