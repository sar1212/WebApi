using Moq;
using Services;
using WebApi.Controllers;

namespace Tests.UnitTests
{
    public class PasswordControllerTests
    {
        [Fact]
        public void Post_ReturnsThePasswordScore()
        {
            Mock<IPasswordValidation> passwordValidation = new();
            passwordValidation.Setup(validation => validation.GetPasswordStrength("secret")).Returns(3);
            PasswordController controller = new PasswordController(passwordValidation.Object);

            Assert.Equal(3, ControllerTestHelpers.AssertOk(controller.Post("secret")));
        }
    }
}
