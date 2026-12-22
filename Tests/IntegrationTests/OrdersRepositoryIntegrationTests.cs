using Entity;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace Tests.IntegrationTests
{
    [Trait("Category", "Integration")]
    public class OrdersRepositoryIntegrationTests : IntegrationTestBase
    {
        private const int MissingId = int.MaxValue;
        private static readonly DateTime OrderDate = new(2026, 12, 21);

        private readonly User _user = TestData.CreateUser();
        private readonly Product _atlas = TestData.CreateProduct(TestData.CreateCategory(), "Atlas", 30.25);
        private readonly OrdersRepository _repository;

        public OrdersRepositoryIntegrationTests(DatabaseFixture database) : base(database)
        {
            _repository = new OrdersRepository(Context);
        }

        private Order CreateOrder(int productId, int quantity = 2)
        {
            return new Order
            {
                UserId = _user.Id,
                Date = OrderDate,
                OrderSum = 60.5m,
                OrderItems = [TestData.CreateOrderItem(productId, quantity)]
            };
        }

        [Fact]
        public async Task AddOrder_ValidOrder_SavesTheOrderAndItsItems()
        {
            // Arrange
            await Save(_user, _atlas);

            // Act
            Order result = await _repository.AddOrder(CreateOrder(_atlas.Id));

            // Assert
            Order savedOrder = await Read(context => context.Orders.Include(order => order.OrderItems).SingleAsync());
            Assert.True(result.Id > 0);
            Assert.Equal(result.Id, savedOrder.Id);
            Assert.Equal(_user.Id, savedOrder.UserId);
            Assert.Equal(OrderDate, savedOrder.Date);
            Assert.Equal(60.5m, savedOrder.OrderSum);
            OrderItem savedItem = Assert.Single(savedOrder.OrderItems);
            Assert.Equal(_atlas.Id, savedItem.ProductId);
            Assert.Equal(2, savedItem.Quantity);
        }

        [Fact]
        public async Task AddOrder_UnknownProduct_ThrowsDbUpdateExceptionAndSavesNothing()
        {
            // Arrange
            await Save(_user);

            // Act and Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => _repository.AddOrder(CreateOrder(MissingId)));
            Assert.False(await Read(context => context.Orders.AnyAsync()));
        }

        [Fact]
        public async Task AddOrder_OrderWithoutItems_SavesTheOrder()
        {
            // Arrange
            await Save(_user);
            Order order = new() { UserId = _user.Id, Date = OrderDate, OrderSum = 0 };

            // Act
            await _repository.AddOrder(order);

            // Assert
            Order savedOrder = await Read(context => context.Orders.Include(order => order.OrderItems).SingleAsync());
            Assert.Equal(_user.Id, savedOrder.UserId);
            Assert.Empty(savedOrder.OrderItems);
        }

        [Fact]
        public async Task AddOrder_UnknownUser_ThrowsDbUpdateExceptionAndSavesNothing()
        {
            // Arrange
            await Save(_atlas);
            Order order = CreateOrder(_atlas.Id);
            order.UserId = MissingId;

            // Act and Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => _repository.AddOrder(order));
            Assert.False(await Read(context => context.Orders.AnyAsync()));
        }

        [Fact]
        public async Task AddOrder_NullOrder_ThrowsArgumentNullException()
        {
            // Act and Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => _repository.AddOrder(null!));
        }

        [Fact]
        public async Task GetOrderById_ReturnsTheRequestedOrderWithItsItemsAndProducts()
        {
            // Arrange
            await Save(_user, _atlas);
            Order requestedOrder = CreateOrder(_atlas.Id, quantity: 2);
            await Save(requestedOrder, CreateOrder(_atlas.Id, quantity: 9));

            // Act
            Order? result = await _repository.GetOrderById(requestedOrder.Id);

            // Assert
            Assert.NotNull(result);
            OrderItem item = Assert.Single(result.OrderItems);
            Assert.Equal(2, item.Quantity);
            Assert.Equal("Atlas", item.Product?.ProductName);
        }

        [Fact]
        public async Task GetOrderById_MissingOrder_ReturnsNull()
        {
            // Act
            Order? result = await _repository.GetOrderById(MissingId);

            // Assert
            Assert.Null(result);
        }
    }
}
