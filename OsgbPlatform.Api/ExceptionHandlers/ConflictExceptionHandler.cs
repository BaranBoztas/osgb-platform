using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OsgbPlatform.Application.Exceptions;

namespace OsgbPlatform.Api.ExceptionHandlers
{
    public class ConflictExceptionHandler : IExceptionHandler
    {
        private readonly IProblemDetailsService _problemDetailsService;

        // Registered as a singleton: depend only on singletons.
        public ConflictExceptionHandler(IProblemDetailsService problemDetailsService)
        {
            _problemDetailsService = problemDetailsService;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is not ConflictException)
            {
                return false;
            }

            httpContext.Response.StatusCode = StatusCodes.Status409Conflict;

            // Detail is shown to the client.
            await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Detail = exception.Message
                }
            });

            // Handled even if no body was written; false would log an expected conflict as an error.
            return true;
        }
    }
}
