using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Logging;
using Moq;
using WebApi;

namespace Tests.UnitTests
{
    public class ErrorHandlingMiddlewareTests
    {
        private readonly Mock<ILogger<ErrorHandlingMiddleware>> _logger = new();
        private readonly DefaultHttpContext _httpContext = new();
        private readonly InvalidOperationException _exception = new("secret database details");

        public ErrorHandlingMiddlewareTests()
        {
            _httpContext.Response.Body = new MemoryStream();
        }

        private void VerifyErrorLogged(Times times)
        {
            _logger.Verify(logger => logger.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                _exception,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()), times);
        }

        [Fact]
        public async Task Invoke_NoException_LeavesTheResponseUnchanged()
        {
            ErrorHandlingMiddleware middleware = new ErrorHandlingMiddleware(httpContext =>
            {
                httpContext.Response.StatusCode = StatusCodes.Status201Created;
                return Task.CompletedTask;
            });

            await middleware.Invoke(_httpContext, _logger.Object);

            Assert.Equal(StatusCodes.Status201Created, _httpContext.Response.StatusCode);
            VerifyErrorLogged(Times.Never());
        }

        [Fact]
        public async Task Invoke_Exception_LogsItAndReturns500WithoutItsDetails()
        {
            ErrorHandlingMiddleware middleware = new ErrorHandlingMiddleware(_ => throw _exception);

            await middleware.Invoke(_httpContext, _logger.Object);

            _httpContext.Response.Body.Position = 0;
            string body = await new StreamReader(_httpContext.Response.Body).ReadToEndAsync();
            Assert.Equal(StatusCodes.Status500InternalServerError, _httpContext.Response.StatusCode);
            Assert.Contains("An unexpected error occurred", body);
            Assert.DoesNotContain(_exception.Message, body);
            VerifyErrorLogged(Times.Once());
        }

        [Fact]
        public async Task Invoke_ExceptionAfterTheResponseStarted_LogsItAndThrowsAgain()
        {
            Mock<IHttpResponseFeature> startedResponse = new();
            startedResponse.Setup(response => response.HasStarted).Returns(true);
            _httpContext.Features.Set(startedResponse.Object);
            ErrorHandlingMiddleware middleware = new ErrorHandlingMiddleware(_ => throw _exception);

            InvalidOperationException thrown = await Assert.ThrowsAsync<InvalidOperationException>(
                () => middleware.Invoke(_httpContext, _logger.Object));

            Assert.Same(_exception, thrown);
            VerifyErrorLogged(Times.Once());
        }
    }
}
