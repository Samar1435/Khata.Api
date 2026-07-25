using Khata.Api.Application.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Khata.Api.WebApi.Controllers;

[ApiController]
public abstract class BaseApiController : ControllerBase
{
    protected IMediator Mediator { get; }

    protected BaseApiController(IMediator mediator)
    {
        Mediator = mediator;
    }

    protected IActionResult ResponseHandler(ResponseResult result)
    {
        if (result.IsSuccess)
        {
            return Ok(result);
        }

        return BadRequest(result);
    }

    protected IActionResult ResponseHandler<T>(ResponseResult<T> result)
    {
        if (result.IsSuccess)
        {
            return Ok(result);
        }

        return BadRequest(result);
    }

    protected Guid GetUserId()
    {
        var sub = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (Guid.TryParse(sub, out var userId))
        {
            return userId;
        }

        throw new UnauthorizedAccessException("User id claim missing.");
    }
}
