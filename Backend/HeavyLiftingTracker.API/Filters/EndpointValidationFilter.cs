using System.ComponentModel.DataAnnotations;

namespace HeavyLiftingTracker.API.Filters
{
    // Generic validation filter for Minimal APIs
    public class EndpointValidationFilter<T> : IEndpointFilter where T : class
    {
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            // Find the DTO parameter from the endpoint arguments
            var argToValidate = context.Arguments.FirstOrDefault(a => a is T) as T;

            if (argToValidate == null)
            {
                return Results.BadRequest("Invalid payload.");
            }

            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(argToValidate);

            bool isValid = Validator.TryValidateObject(argToValidate, validationContext, validationResults, true);

            if (!isValid)
            {
                // Return 400 Bad Request with validation errors immediately
                var errors = validationResults.Select(r => r.ErrorMessage).ToList();
                return Results.BadRequest(new { Errors = errors });
            }

            // Proceed to the actual endpoint logic if valid
            return await next(context);
        }
    }
}
