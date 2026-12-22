using Entity;
using Services;

namespace WebApi
{
    public class RatingMiddleware
    {
        private readonly RequestDelegate _next;

        public RatingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext, IRatingBL ratingBL, ILogger<RatingMiddleware> logger)
        {
            await TrySaveRating(httpContext.Request, ratingBL, logger);
            await _next(httpContext);
        }

        // Recording a request must never fail the request itself.
        // Logged as a warning and not an error, so that a database outage doesn't send an email for every request.
        private static async Task TrySaveRating(HttpRequest request, IRatingBL ratingBL, ILogger<RatingMiddleware> logger)
        {
            try
            {
                await ratingBL.SaveRating(CreateRating(request));
            }
            catch (Exception e)
            {
                logger.LogWarning(e, "Could not save the rating of {Method} {Path}", request.Method, request.Path);
            }
        }

        private static Rating CreateRating(HttpRequest request)
        {
            return new Rating
            {
                Host = request.Host.ToString(),
                Method = request.Method,
                Path = request.Path,
                Referer = request.Headers.Referer,
                UserAgent = request.Headers.UserAgent,
                RecordDate = DateTime.Now
            };
        }
    }

    public static class RatingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRatingMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RatingMiddleware>();
        }
    }
}
