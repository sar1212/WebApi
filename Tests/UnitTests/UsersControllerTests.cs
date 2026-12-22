using DTOs;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Services;
using WebApi.Controllers;

namespace Tests.UnitTests
{
    public class UsersControllerTests
    {
        private const int UserId = 7;
        private const string Email = "dana@example.com";

        // The front end compares the response body to this text.
        private const string WeakPasswordMessage = "Weak password";

        private static readonly UserDTORequest Request = new(Email, TestData.StrongPassword, "Dana", "Levi");

        private readonly Mock<IUsersServices> _usersService = new();
        private readonly Mock<IPasswordValidation> _passwordValidation = new();
        private readonly UsersController _controller;

        public UsersControllerTests()
        {
            SetupPasswordIsStrong(true);
            _controller = new UsersController(
                _usersService.Object,
                _passwordValidation.Object,
                ControllerTestHelpers.CreateMapper(),
                NullLogger<UsersController>.Instance);
        }

        private void SetupPasswordIsStrong(bool isStrong)
        {
            _passwordValidation.Setup(validation => validation.IsStrongEnough(TestData.StrongPassword)).Returns(isStrong);
        }

        private static void AssertDana(UserDTOResponse user)
        {
            Assert.Equal(UserId, user.Id);
            Assert.Equal(Email, user.Email);
            Assert.Equal("Dana", user.FirstName);
            Assert.Equal("Levi", user.LastName);
        }

        private static bool HasRequestDetails(User user)
        {
            return user.Email == Request.Email && user.Password == Request.Password
                && user.FirstName == Request.FirstName && user.LastName == Request.LastName;
        }

        [Fact]
        public async Task Get_ExistingUser_ReturnsIt()
        {
            _usersService.Setup(service => service.GetUserById(UserId)).ReturnsAsync(TestData.CreateUser(Email, id: UserId));

            AssertDana(ControllerTestHelpers.AssertOk(await _controller.Get(UserId)));
        }

        [Fact]
        public async Task Get_MissingUser_ReturnsNotFound()
        {
            _usersService.Setup(service => service.GetUserById(99)).ReturnsAsync((User?)null);

            Assert.IsType<NotFoundResult>((await _controller.Get(99)).Result);
        }

        [Fact]
        public async Task PostLogin_CorrectDetails_ReturnsTheUser()
        {
            _usersService.Setup(service => service.Login(It.Is<LoginUser>(loginUser =>
                    loginUser.Email == Email && loginUser.Password == TestData.StrongPassword)))
                .ReturnsAsync(TestData.CreateUser(Email, id: UserId));

            AssertDana(ControllerTestHelpers.AssertOk(
                await _controller.PostLogin(new LogInUserDTO(Email, TestData.StrongPassword))));
        }

        [Fact]
        public async Task PostLogin_WrongDetails_ReturnsNoContent()
        {
            _usersService.Setup(service => service.Login(It.IsAny<LoginUser>())).ReturnsAsync((User?)null);

            Assert.IsType<NoContentResult>((await _controller.PostLogin(new LogInUserDTO(Email, "wrong"))).Result);
        }

        [Fact]
        public async Task PostSignUp_ValidUser_SavesItAndReturnsCreated()
        {
            _usersService.Setup(service => service.SignUp(It.Is<User>(user => HasRequestDetails(user))))
                .ReturnsAsync(TestData.CreateUser(Email, id: UserId));

            ActionResult<UserDTOResponse> result = await _controller.PostSignUp(Request);

            AssertDana(ControllerTestHelpers.AssertCreated(result, UserId));
        }

        [Fact]
        public async Task PostSignUp_WeakPassword_ReturnsBadRequestAndSavesNothing()
        {
            SetupPasswordIsStrong(false);

            ActionResult<UserDTOResponse> result = await _controller.PostSignUp(Request);

            Assert.Equal(WeakPasswordMessage, Assert.IsType<BadRequestObjectResult>(result.Result).Value);
            _usersService.Verify(service => service.SignUp(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task PostSignUp_EmailTaken_ReturnsConflictAndSavesNothing()
        {
            _usersService.Setup(service => service.IsEmailTaken(Email)).ReturnsAsync(true);

            ActionResult<UserDTOResponse> result = await _controller.PostSignUp(Request);

            Assert.IsType<ConflictObjectResult>(result.Result);
            _usersService.Verify(service => service.SignUp(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task Put_ValidUser_UpdatesItAndReturnsOk()
        {
            _usersService.Setup(service => service.UpdateUser(UserId, It.Is<User>(user => HasRequestDetails(user))))
                .ReturnsAsync(TestData.CreateUser(Email, id: UserId));

            AssertDana(ControllerTestHelpers.AssertOk(await _controller.Put(UserId, Request)));
        }

        [Fact]
        public async Task Put_MissingUser_ReturnsNotFound()
        {
            _usersService.Setup(service => service.UpdateUser(99, It.IsAny<User>())).ReturnsAsync((User?)null);

            Assert.IsType<NotFoundResult>((await _controller.Put(99, Request)).Result);
        }

        [Fact]
        public async Task Put_WeakPassword_ReturnsBadRequestAndUpdatesNothing()
        {
            SetupPasswordIsStrong(false);

            ActionResult<UserDTOResponse> result = await _controller.Put(UserId, Request);

            Assert.Equal(WeakPasswordMessage, Assert.IsType<BadRequestObjectResult>(result.Result).Value);
            _usersService.Verify(service => service.UpdateUser(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task Put_NewEmailTaken_ReturnsConflictAndUpdatesNothing()
        {
            _usersService.Setup(service => service.IsNewEmailTaken(UserId, Email)).ReturnsAsync(true);

            ActionResult<UserDTOResponse> result = await _controller.Put(UserId, Request);

            Assert.IsType<ConflictObjectResult>(result.Result);
            _usersService.Verify(service => service.UpdateUser(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
        }
    }
}
