using System.Net;
using FluentValidation;
using Khata.Api.Domain.Exceptions;

namespace Khata.Api.WebApi.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context).ConfigureAwait(false);
        }
        catch (ValidationException ex)
        {
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            await context.Response.WriteAsJsonAsync(new
            {
                isSuccess = false,
                errorMessage = string.Join("; ", ex.Errors.Select(e => e.ErrorMessage)),
                errors = ex.Errors.Select(e => e.ErrorMessage).ToArray()
            }).ConfigureAwait(false);
        }
        catch (NotFoundException ex)
        {
            context.Response.StatusCode = (int)HttpStatusCode.NotFound;
            await context.Response.WriteAsJsonAsync(new
            {
                isSuccess = false,
                errorMessage = ex.Message,
                errors = new[] { ex.Message }
            }).ConfigureAwait(false);
        }
    }
}
