using Entity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Components.RenderTree;
using Microsoft.AspNetCore.Http;
using Services;
using System.Threading.Tasks;

namespace WebApi
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class RatingMiddleware
    {
        private readonly RequestDelegate _next;

        public RatingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext, IRatingBL iratingbl)
        {
            IRatingBL ratingBL = iratingbl;
          
            Rating rating = new Rating
            {
                Host = httpContext.Request.Host.ToString(),
                Method=httpContext.Request.Method,
                Path= httpContext.Request.Path,
                Referer= httpContext.Request.Headers.Referer,
                UserAgent =httpContext.Request.Headers.UserAgent,
                RecordDate=DateTime.Now
            };
            await ratingBL.SaveRating(rating);
            await _next(httpContext);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class RatingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRatingMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RatingMiddleware>();
        }
    }
}
