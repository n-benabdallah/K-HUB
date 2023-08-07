using Hkn.Core.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace Hkn.Presentation.WebApi.Extensions;

public static class IApplicationBuilderExceptionsExtensions
{
    public static IApplicationBuilder UseHokenExceptionHandler(this IApplicationBuilder builder)
    {
        _ = builder.UseExceptionHandler(exceptionHandler =>
        {
            exceptionHandler.Run(async context =>
            {
                IExceptionHandlerPathFeature? exceptionHandlerFeature = context.Features.Get<IExceptionHandlerPathFeature>();
                if (exceptionHandlerFeature?.Error is NotFoundResourceException notFoundResourceException)
                {
                    context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                    await context.Response.WriteAsync(string.Empty);
                }
                if (exceptionHandlerFeature?.Error is UnauthorizedActionAccessException unauthorizedActionAccessException)
                {
                    context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    await context.Response.WriteAsync(string.Empty);
                }
                if (exceptionHandlerFeature?.Error is UnauthorizedResourceAccessException unauthorizedAccessResourceException)
                {
                    context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    await context.Response.WriteAsync(string.Empty);
                }
                if (exceptionHandlerFeature?.Error is ValidationException validationException)
                {
                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    await context.Response.WriteAsJsonAsync(validationException.ToString());
                }
            });
        });

        return builder;
    }
}
