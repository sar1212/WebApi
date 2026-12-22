using Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Services;
using WebApi;

namespace Tests.UnitTests
{
    public class RatingMiddlewareTests
    {
        [Fact]
        public async Task Invoke_SavesTheRequestDetailsAndThenCallsTheNextMiddleware()
        {
            List<string> calls = [];
            Rating? savedRating = null;
            Mock<IRatingBL> ratingBL = new();
            ratingBL.Setup(bl => bl.SaveRating(It.IsAny<Rating>()))
                .Callback((Rating rating) =>
                {
                    savedRating = rating;
                    calls.Add("save");
                })
                .ReturnsAsync(1);
            RatingMiddleware middleware = new RatingMiddleware(_ =>
            {
                calls.Add("next");
                return Task.CompletedTask;
            });
            DateTime before = DateTime.Now;

            await middleware.Invoke(CreateHttpContext(), ratingBL.Object, NullLogger<RatingMiddleware>.Instance);

            Assert.Equal(["save", "next"], calls);
            Assert.NotNull(savedRating);
            Assert.Equal("localhost:5058", savedRating.Host);
            Assert.Equal("GET", savedRating.Method);
            Assert.Equal("/api/Products", savedRating.Path);
            Assert.Equal("http://localhost/Home.html", savedRating.Referer);
            Assert.Equal("test-agent", savedRating.UserAgent);
            Assert.InRange(savedRating.RecordDate!.Value, before, DateTime.Now);
        }

        [Fact]
        public async Task Invoke_SavingFails_LogsAWarningAndStillCallsTheNextMiddleware()
        {
            bool isNextCalled = false;
            Mock<IRatingBL> ratingBL = new();
            ratingBL.Setup(bl => bl.SaveRating(It.IsAny<Rating>()))
                .ThrowsAsync(new InvalidOperationException("Database is down"));
            Mock<ILogger<RatingMiddleware>> logger = new();
            RatingMiddleware middleware = new RatingMiddleware(_ =>
            {
                isNextCalled = true;
                return Task.CompletedTask;
            });

            await middleware.Invoke(CreateHttpContext(), ratingBL.Object, logger.Object);

            Assert.True(isNextCalled);
            logger.Verify(log => log.Log(
                    LogLevel.Warning,
                    It.IsAny<EventId>(),
                    It.IsAny<It.IsAnyType>(),
                    It.IsAny<InvalidOperationException>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }

        private static DefaultHttpContext CreateHttpContext()
        {
            DefaultHttpContext httpContext = new DefaultHttpContext();
            httpContext.Request.Host = new HostString("localhost", 5058);
            httpContext.Request.Method = "GET";
            httpContext.Request.Path = "/api/Products";
            httpContext.Request.Headers.Referer = "http://localhost/Home.html";
            httpContext.Request.Headers.UserAgent = "test-agent";
            return httpContext;
        }
    }
}
