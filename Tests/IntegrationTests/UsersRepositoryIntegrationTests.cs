using Entity;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace Tests.IntegrationTests
{
    [Trait("Category", "Integration")]
    public class UsersRepositoryIntegrationTests : IntegrationTestBase
    {
        private const int MissingId = int.MaxValue;
        private const string Email = "dana@example.com";
        private const int MaxTextLength = 50;

        private readonly UsersRepository _repository;

        public UsersRepositoryIntegrationTests(DatabaseFixture database) : base(database)
        {
            _repository = new UsersRepository(Context);
        }

        private async Task<User> SaveUserWithOrder()
        {
            User user = TestData.CreateUser(Email);
            Product atlas = TestData.CreateProduct(TestData.CreateCategory(), "Atlas");
            user.Orders.Add(new Order
            {
                Date = new DateTime(2026, 12, 21),
                OrderItems = [new OrderItem { Product = atlas, Quantity = 2 }]
            });
            await Save(user);
            return user;
        }

        private static void AssertHasTheOrder(User? user)
        {
            Assert.NotNull(user);
            OrderItem item = Assert.Single(Assert.Single(user.Orders).OrderItems);
            Assert.Equal("Atlas", item.Product?.ProductName);
        }

        private async Task<User?> GetUser(string email, string password)
        {
            return await _repository.GetUser(new LoginUser { Email = email, Password = password });
        }

        [Fact]
        public async Task AddUser_ValidUser_SavesUserToDatabaseAndSetsItsId()
        {
            // Arrange
            User user = TestData.CreateUser(Email, firstName: "דנה");

            // Act
            User result = await _repository.AddUser(user);

            // Assert
            User savedUser = await Read(context => context.Users.SingleAsync());
            Assert.True(result.Id > 0);
            Assert.Equal(result.Id, savedUser.Id);
            Assert.Equal(Email, savedUser.Email);
            Assert.Equal(TestData.StrongPassword, savedUser.Password);
            Assert.Equal("דנה", savedUser.FirstName);
            Assert.Equal("Levi", savedUser.LastName);
        }

        [Fact]
        public async Task AddUser_EmailLongerThanTheColumn_ThrowsDbUpdateException()
        {
            // Arrange
            User user = TestData.CreateUser(new string('a', MaxTextLength - 11) + "@example.com");

            // Act and Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => _repository.AddUser(user));
        }

        [Fact]
        public async Task AddUser_MissingRequiredField_ThrowsDbUpdateException()
        {
            // Arrange
            User user = TestData.CreateUser(Email);
            user.FirstName = null!;

            // Act and Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => _repository.AddUser(user));
        }

        // Checking that the email is free is the service's job, so the repository saves both users.
        [Fact]
        public async Task AddUser_EmailAlreadyTaken_SavesASecondUser()
        {
            // Arrange
            await Save(TestData.CreateUser(Email, firstName: "Dana"));

            // Act
            await _repository.AddUser(TestData.CreateUser(Email, firstName: "Noa"));

            // Assert
            List<string> firstNames = await Read(context => context.Users.Select(user => user.FirstName).ToListAsync());
            Assert.Equal(["Dana", "Noa"], firstNames.Order());
        }

        [Fact]
        public async Task GetUserById_LoadsTheOrdersWithTheirProducts()
        {
            // Arrange
            User user = await SaveUserWithOrder();

            // Act
            User? result = await _repository.GetUserById(user.Id);

            // Assert
            AssertHasTheOrder(result);
        }

        [Fact]
        public async Task GetUserById_MissingUser_ReturnsNull()
        {
            // Act
            User? result = await _repository.GetUserById(MissingId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetUser_ValidCredentials_ReturnsUserWithTheOrders()
        {
            // Arrange
            await SaveUserWithOrder();

            // Act
            User? result = await GetUser(Email, TestData.StrongPassword);

            // Assert
            AssertHasTheOrder(result);
        }

        // SQL Server ignores letter case when it compares text, so the email is found in any case.
        [Fact]
        public async Task GetUser_EmailInAnotherCase_ReturnsUser()
        {
            // Arrange
            await Save(TestData.CreateUser(Email));

            // Act
            User? result = await GetUser(Email.ToUpperInvariant(), TestData.StrongPassword);

            // Assert
            Assert.Equal(Email, result?.Email);
        }

        // The password must still match exactly, although the database ignores letter case.
        [Fact]
        public async Task GetUser_PasswordInAnotherCase_ReturnsNull()
        {
            // Arrange
            await Save(TestData.CreateUser(Email));

            // Act
            User? result = await GetUser(Email, TestData.StrongPassword.ToUpperInvariant());

            // Assert
            Assert.Null(result);
        }

        [Theory]
        [InlineData(Email, "wrong")]
        [InlineData("invalid@example.com", TestData.StrongPassword)]
        public async Task GetUser_InvalidCredentials_ReturnsNull(string email, string password)
        {
            // Arrange
            await Save(TestData.CreateUser(Email));

            // Act
            User? result = await GetUser(email, password);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetUser_ValidCredentialsMultipleUsers_ReturnsRightUser()
        {
            // Arrange
            await Save(
                TestData.CreateUser(Email, "first-password", "Dana"),
                TestData.CreateUser(Email, "second-password", "Noa"));

            // Act
            User? result = await GetUser(Email, "second-password");

            // Assert
            Assert.Equal("Noa", result?.FirstName);
        }

        [Fact]
        public async Task IsEmailTaken_EmailInAnotherCase_ReturnsTrue()
        {
            // Arrange
            await Save(TestData.CreateUser(Email));

            // Act
            bool isTaken = await _repository.IsEmailTaken(Email.ToUpperInvariant());

            // Assert
            Assert.True(isTaken);
        }

        [Fact]
        public async Task UpdateUser_ExistingUser_SavesTheNewDetailsOfThatUserOnly()
        {
            // Arrange
            User dana = TestData.CreateUser(Email);
            User noa = TestData.CreateUser("noa@example.com", firstName: "Noa");
            await Save(dana, noa);

            // Act
            await _repository.UpdateUser(dana.Id, TestData.CreateUser("new@example.com", "new-password", "Daniela"));

            // Assert
            User savedDana = await Read(context => context.Users.SingleAsync(user => user.Id == dana.Id));
            User savedNoa = await Read(context => context.Users.SingleAsync(user => user.Id == noa.Id));
            Assert.Equal("new@example.com", savedDana.Email);
            Assert.Equal("new-password", savedDana.Password);
            Assert.Equal("Daniela", savedDana.FirstName);
            Assert.Equal("noa@example.com", savedNoa.Email);
            Assert.Equal("Noa", savedNoa.FirstName);
        }

        [Fact]
        public async Task UpdateUser_ExistingUser_KeepsTheOrdersAndReturnsThem()
        {
            // Arrange
            User user = await SaveUserWithOrder();

            // Act
            User? result = await _repository.UpdateUser(user.Id, TestData.CreateUser(firstName: "Daniela"));

            // Assert
            Assert.Equal("Daniela", result?.FirstName);
            AssertHasTheOrder(result);
            Assert.Equal(1, await Read(context => context.Orders.CountAsync()));
        }

        [Fact]
        public async Task UpdateUser_MissingUser_ReturnsNullAndDoesNotAddAUser()
        {
            // Act
            User? result = await _repository.UpdateUser(MissingId, TestData.CreateUser());

            // Assert
            Assert.Null(result);
            Assert.False(await Read(context => context.Users.AnyAsync()));
        }
    }
}
