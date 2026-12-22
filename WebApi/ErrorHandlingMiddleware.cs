namespace WebApi
{
    public class ErrorHandlingMiddleware
    {
        private const string GeneralErrorMessage = "An unexpected error occurred. Please try again later.";

        private readonly RequestDelegate _next;

        public ErrorHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext, ILogger<ErrorHandlingMiddleware> logger)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception e)
            {
                logger.LogError(e, "Unhandled exception in {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);

                // The status code can't be changed once the response has started.
                if (httpContext.Response.HasStarted)
                    throw;

                httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await httpContext.Response.WriteAsJsonAsync(new { message = GeneralErrorMessage });
            }
        }
    }

    public static class ErrorHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseErrorHandlingMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ErrorHandlingMiddleware>();
        }
    }
}
