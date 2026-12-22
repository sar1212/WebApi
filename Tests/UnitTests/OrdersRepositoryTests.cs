using Entity;
using Moq;
using Moq.EntityFrameworkCore;
using Repository;

namespace Tests.UnitTests
{
    public class OrdersRepositoryTests
    {
        private const int MissingId = int.MaxValue;

        private readonly Mock<ShopContext> _mockContext = new();
        private readonly List<Order> _orders = [];
        private readonly OrdersRepository _repository;

        public OrdersRepositoryTests()
        {
            _mockContext.Setup(context => context.Orders).ReturnsDbSet(_orders);
            _repository = new OrdersRepository(_mockContext.Object);
        }

        private static Order CreateOrder(int id, int quantity)
        {
            Product atlas = TestData.CreateProduct(TestData.CreateCategory(), "Atlas", id: 5);
            return new Order
            {
                Id = id,
                UserId = 1,
                OrderSum = 60.5m,
                OrderItems = [new OrderItem { ProductId = atlas.Id, Product = atlas, Quantity = quantity }]
            };
        }

        [Fact]
        public async Task AddOrder_AddsTheOrderAndSavesOnce()
        {
            // Arrange
            Order order = CreateOrder(id: 0, quantity: 2);

            // Act
            Order result = await _repository.AddOrder(order);

            // Assert
            Assert.Same(order, result);
            Mock.Get(_mockContext.Object.Orders).Verify(orders => orders.AddAsync(order, It.IsAny<CancellationToken>()), Times.Once);
            _mockContext.Verify(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetOrderById_ReturnsTheRequestedOrder()
        {
            // Arrange
            Order requestedOrder = CreateOrder(id: 1, quantity: 2);
            _orders.AddRange([requestedOrder, CreateOrder(id: 2, quantity: 9)]);

            // Act
            Order? result = await _repository.GetOrderById(1);

            // Assert
            Assert.Same(requestedOrder, result);
        }

        [Fact]
        public async Task GetOrderById_MissingOrder_ReturnsNull()
        {
            // Arrange
            _orders.Add(CreateOrder(id: 1, quantity: 2));

            // Act
            Order? result = await _repository.GetOrderById(MissingId);

            // Assert
            Assert.Null(result);
        }
    }
}
