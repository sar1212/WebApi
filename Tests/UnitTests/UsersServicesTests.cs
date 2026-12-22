using Entity;
using Moq;
using Repository;
using Services;

namespace Tests.UnitTests
{
    public class UsersServicesTests
    {
        private const int UserId = 7;
        private const string CurrentEmail = "dana@example.com";
        private const string NewEmail = "new@example.com";

        private readonly Mock<IUsersRepository> _repository = new(MockBehavior.Strict);
        private readonly UsersServices _service;

        public UsersServicesTests()
        {
            _service = new UsersServices(_repository.Object);
        }

        private void SetupCurrentUser(User? user)
        {
            _repository.Setup(repository => repository.GetUserById(UserId)).ReturnsAsync(user);
        }

        [Fact]
        public async Task GetUserById_ExistingUser_ReturnsIt()
        {
            User user = TestData.CreateUser(id: UserId);
            SetupCurrentUser(user);

            Assert.Same(user, await _service.GetUserById(UserId));
        }

        [Fact]
        public async Task GetUserById_MissingUser_ReturnsNull()
        {
            SetupCurrentUser(null);

            Assert.Null(await _service.GetUserById(UserId));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task IsEmailTaken_ReturnsTheRepositoryAnswer(bool isTaken)
        {
            _repository.Setup(repository => repository.IsEmailTaken(NewEmail)).ReturnsAsync(isTaken);

            Assert.Equal(isTaken, await _service.IsEmailTaken(NewEmail));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task IsNewEmailTaken_ChangedEmail_ReturnsWhetherAnotherUserHasIt(bool isTaken)
        {
            SetupCurrentUser(TestData.CreateUser(CurrentEmail, id: UserId));
            _repository.Setup(repository => repository.IsEmailTaken(NewEmail)).ReturnsAsync(isTaken);

            Assert.Equal(isTaken, await _service.IsNewEmailTaken(UserId, NewEmail));
        }

        [Theory]
        [InlineData(CurrentEmail)]
        [InlineData("DANA@Example.com")]
        public async Task IsNewEmailTaken_SameEmail_ReturnsFalseEvenIfTheEmailExists(string sameEmail)
        {
            SetupCurrentUser(TestData.CreateUser(CurrentEmail, id: UserId));
            _repository.Setup(repository => repository.IsEmailTaken(It.IsAny<string>())).ReturnsAsync(true);

            Assert.False(await _service.IsNewEmailTaken(UserId, sameEmail));
        }

        [Fact]
        public async Task IsNewEmailTaken_MissingUser_ReturnsFalse()
        {
            SetupCurrentUser(null);
            _repository.Setup(repository => repository.IsEmailTaken(It.IsAny<string>())).ReturnsAsync(true);

            Assert.False(await _service.IsNewEmailTaken(UserId, NewEmail));
        }

        [Fact]
        public async Task Login_CorrectDetails_ReturnsTheUser()
        {
            LoginUser loginUser = new LoginUser { Email = CurrentEmail, Password = TestData.StrongPassword };
            User user = TestData.CreateUser(CurrentEmail);
            _repository.Setup(repository => repository.GetUser(loginUser)).ReturnsAsync(user);

            Assert.Same(user, await _service.Login(loginUser));
        }

        [Fact]
        public async Task Login_WrongDetails_ReturnsNull()
        {
            LoginUser loginUser = new LoginUser { Email = CurrentEmail, Password = "wrong" };
            _repository.Setup(repository => repository.GetUser(loginUser)).ReturnsAsync((User?)null);

            Assert.Null(await _service.Login(loginUser));
        }

        [Fact]
        public async Task SignUp_SavesTheUserOnceAndReturnsTheSavedUser()
        {
            User newUser = TestData.CreateUser();
            User savedUser = TestData.CreateUser(id: UserId);
            _repository.Setup(repository => repository.AddUser(newUser)).ReturnsAsync(savedUser);

            Assert.Same(savedUser, await _service.SignUp(newUser));
            _repository.Verify(repository => repository.AddUser(newUser), Times.Once);
        }

        [Fact]
        public async Task UpdateUser_ExistingUser_ReturnsTheUpdatedUser()
        {
            User changes = TestData.CreateUser(firstName: "Noa");
            User updatedUser = TestData.CreateUser(firstName: "Noa", id: UserId);
            _repository.Setup(repository => repository.UpdateUser(UserId, changes)).ReturnsAsync(updatedUser);

            Assert.Same(updatedUser, await _service.UpdateUser(UserId, changes));
        }

        [Fact]
        public async Task UpdateUser_MissingUser_ReturnsNull()
        {
            User changes = TestData.CreateUser();
            _repository.Setup(repository => repository.UpdateUser(UserId, changes)).ReturnsAsync((User?)null);

            Assert.Null(await _service.UpdateUser(UserId, changes));
        }
    }
}
