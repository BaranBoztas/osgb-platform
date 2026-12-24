using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OsgbPlatform.Application.Exceptions;

namespace OsgbPlatform.Api.ExceptionHandlers
{
    // Same as ConflictExceptionHandler, for 422.
    public class UnprocessableEntityExceptionHandler : IExceptionHandler
    {
        private readonly IProblemDetailsService _problemDetailsService;

        public UnprocessableEntityExceptionHandler(IProblemDetailsService problemDetailsService)
        {
            _problemDetailsService = problemDetailsService;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is not UnprocessableEntityException)
            {
                return false;
            }

            httpContext.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;

            await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status422UnprocessableEntity,
                    Detail = exception.Message
                }
            });

            return true;
        }
    }
}
