using Entity;
using Moq;
using Moq.EntityFrameworkCore;
using Repository;

namespace Tests.UnitTests
{
    public class UsersRepositoryTests
    {
        private const int MissingId = int.MaxValue;
        private const string Email = "dana@example.com";

        private readonly Mock<ShopContext> _mockContext = new();
        private readonly List<User> _users = [];
        private readonly UsersRepository _repository;

        public UsersRepositoryTests()
        {
            _mockContext.Setup(context => context.Users).ReturnsDbSet(_users);
            _repository = new UsersRepository(_mockContext.Object);
        }

        private async Task<User?> GetUser(string email, string password)
        {
            return await _repository.GetUser(new LoginUser { Email = email, Password = password });
        }

        [Fact]
        public async Task GetUserById_ReturnsTheRequestedUser()
        {
            // Arrange
            User noa = TestData.CreateUser("noa@example.com", firstName: "Noa", id: 2);
            _users.AddRange([TestData.CreateUser(id: 1), noa]);

            // Act
            User? user = await _repository.GetUserById(2);

            // Assert
            Assert.Same(noa, user);
        }

        [Fact]
        public async Task GetUserById_MissingUser_ReturnsNull()
        {
            // Arrange
            _users.Add(TestData.CreateUser(id: 1));

            // Act
            User? user = await _repository.GetUserById(MissingId);

            // Assert
            Assert.Null(user);
        }

        [Fact]
        public async Task GetUser_ValidCredentials_ReturnsUser()
        {
            // Arrange
            User dana = TestData.CreateUser(Email, id: 1);
            _users.Add(dana);

            // Act
            User? user = await GetUser(Email, TestData.StrongPassword);

            // Assert
            Assert.Same(dana, user);
        }

        [Theory]
        [InlineData(Email, "wrong")]
        [InlineData("invalid@example.com", TestData.StrongPassword)]
        public async Task GetUser_InvalidCredentials_ReturnsNull(string email, string password)
        {
            // Arrange
            _users.Add(TestData.CreateUser(Email, id: 1));

            // Act
            User? user = await GetUser(email, password);

            // Assert
            Assert.Null(user);
        }

        [Fact]
        public async Task GetUser_PasswordInAnotherCase_ReturnsNull()
        {
            // Arrange
            _users.Add(TestData.CreateUser(Email, id: 1));

            // Act
            User? user = await GetUser(Email, TestData.StrongPassword.ToUpperInvariant());

            // Assert
            Assert.Null(user);
        }

        // The Shop database already has several users with the same email.
        [Fact]
        public async Task GetUser_ValidCredentialsMultipleUsers_ReturnsRightUser()
        {
            // Arrange
            User noa = TestData.CreateUser(Email, "second-password", "Noa", id: 2);
            _users.AddRange([TestData.CreateUser(Email, "first-password", "Dana", id: 1), noa]);

            // Act
            User? user = await GetUser(Email, "second-password");

            // Assert
            Assert.Same(noa, user);
        }

        [Theory]
        [InlineData(Email, true)]
        [InlineData("dana@example.co", false)]
        public async Task IsEmailTaken_ReturnsWhetherAUserHasTheEmail(string email, bool expected)
        {
            // Arrange
            _users.Add(TestData.CreateUser(Email, id: 1));

            // Act
            bool isTaken = await _repository.IsEmailTaken(email);

            // Assert
            Assert.Equal(expected, isTaken);
        }

        [Fact]
        public async Task AddUser_AddsTheUserAndSavesOnce()
        {
            // Arrange
            User user = TestData.CreateUser(Email);

            // Act
            User result = await _repository.AddUser(user);

            // Assert
            Assert.Same(user, result);
            Mock.Get(_mockContext.Object.Users).Verify(users => users.AddAsync(user, It.IsAny<CancellationToken>()), Times.Once);
            _mockContext.Verify(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        // The successful update uses the change tracker, which a mocked context doesn't have,
        // so it is tested in UsersRepositoryIntegrationTests.
        [Fact]
        public async Task UpdateUser_MissingUser_ReturnsNullAndDoesNotSave()
        {
            // Arrange
            _users.Add(TestData.CreateUser(id: 1));

            // Act
            User? result = await _repository.UpdateUser(MissingId, TestData.CreateUser());

            // Assert
            Assert.Null(result);
            _mockContext.Verify(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
