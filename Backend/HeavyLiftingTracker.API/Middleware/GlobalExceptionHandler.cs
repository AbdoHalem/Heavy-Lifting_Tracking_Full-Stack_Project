using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace HeavyLiftingTracker.API.Middleware
{
    // Modern Global Exception Handler for .NET 8+
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext,
             Exception exception, CancellationToken cancellationToken)
        {
            // 1. Log the exact error securely on the server
            _logger.LogError(exception, "An unexpected error occurred: {Message}", exception.Message);

            // 2. Determine the status code based on the exception type
            int statusCode = exception switch
            {
                Domain.Exceptions.WorkoutNotFoundException => StatusCodes.Status404NotFound,
                Domain.Exceptions.UnauthorizedWorkoutAccessException => StatusCodes.Status403Forbidden,
                Domain.Exceptions.WorkoutSetNotFoundException => StatusCodes.Status404NotFound,
                Domain.Exceptions.DomainException => StatusCodes.Status400BadRequest,
                _ => StatusCodes.Status500InternalServerError
            };

            // 3. Create a generic, safe response for the user
            var problemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Server Error",
                Detail = "An unexpected error occurred. Please try again later."
            };

            // 4. Write the safe response to the HTTP context
            httpContext.Response.StatusCode = problemDetails.Status.Value;
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            // Return true to indicate the exception has been handled and shouldn't crash the app
            return true;
        }
    }
}
