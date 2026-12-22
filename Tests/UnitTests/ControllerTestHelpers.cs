using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebApi;

namespace Tests.UnitTests
{
    internal static class ControllerTestHelpers
    {
        // The real profile, so the controller tests also check the mapping to the DTOs.
        public static IMapper CreateMapper()
        {
            return new MapperConfiguration(config => config.AddProfile<AutoMapping>()).CreateMapper();
        }

        public static T AssertOk<T>(ActionResult<T> result)
        {
            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            return Assert.IsAssignableFrom<T>(ok.Value);
        }

        public static T AssertCreated<T>(ActionResult<T> result, int expectedId)
        {
            CreatedAtActionResult created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal("Get", created.ActionName);
            Assert.Equal(expectedId, created.RouteValues?["id"]);
            return Assert.IsAssignableFrom<T>(created.Value);
        }
    }
}
