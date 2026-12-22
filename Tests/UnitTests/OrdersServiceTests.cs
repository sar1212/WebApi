using Entity;
using Moq;
using Repository;
using Services;

namespace Tests.UnitTests
{
    public class OrdersServiceTests
    {
        private const int UserId = 1;
        private const int BookId = 10;
        private const int GameId = 20;
        private const int MissingId = 999;
        private const int NewOrderId = 100;

        private readonly Mock<IOrdersRepository> _ordersRepository = new();
        private readonly Mock<IProductsRepository> _productsRepository = new();
        private readonly Mock<IUsersRepository> _usersRepository = new();
        private readonly Order _reloadedOrder = new() { Id = NewOrderId };
        private readonly OrdersService _service;

        public OrdersServiceTests()
        {
            Category category = TestData.CreateCategory();
            Product[] products =
            [
                TestData.CreateProduct(category, price: 25, id: BookId),
                TestData.CreateProduct(category, price: 4.5, id: GameId)
            ];

            _usersRepository.Setup(repository => repository.GetUserById(UserId))
                .ReturnsAsync(TestData.CreateUser(id: UserId));
            _productsRepository.Setup(repository => repository.GetProductsByIds(It.IsAny<IEnumerable<int>>()))
                .ReturnsAsync((IEnumerable<int> ids) => products.Where(product => ids.Contains(product.Id)).ToList());
            _ordersRepository.Setup(repository => repository.AddOrder(It.IsAny<Order>()))
                .ReturnsAsync((Order order) =>
                {
                    order.Id = NewOrderId;
                    return order;
                });
            _ordersRepository.Setup(repository => repository.GetOrderById(NewOrderId)).ReturnsAsync(_reloadedOrder);

            _service = new OrdersService(_ordersRepository.Object, _productsRepository.Object, _usersRepository.Object);
        }

        private static Order CreateOrder(params OrderItem[] items)
        {
            return new Order { UserId = UserId, OrderItems = items };
        }

        private void VerifySavedOnceWithSum(decimal expectedSum)
        {
            _ordersRepository.Verify(
                repository => repository.AddOrder(It.Is<Order>(order => order.OrderSum == expectedSum)), Times.Once);
        }

        private void VerifyNothingWasSaved()
        {
            _ordersRepository.Verify(repository => repository.AddOrder(It.IsAny<Order>()), Times.Never);
        }

        [Fact]
        public async Task AddOrder_SavesTheSumOfPriceTimesQuantity()
        {
            Order order = CreateOrder(TestData.CreateOrderItem(BookId, 2), TestData.CreateOrderItem(GameId, 3));

            await _service.AddOrder(order);

            VerifySavedOnceWithSum(63.5m);
        }

        [Fact]
        public async Task AddOrder_IgnoresTheSumThatWasSent()
        {
            Order order = CreateOrder(TestData.CreateOrderItem(BookId, 1));
            order.OrderSum = 0.01m;

            await _service.AddOrder(order);

            VerifySavedOnceWithSum(25m);
        }

        [Fact]
        public async Task AddOrder_SameProductInTwoItems_CountsBoth()
        {
            Order order = CreateOrder(TestData.CreateOrderItem(BookId, 1), TestData.CreateOrderItem(BookId, 2));

            await _service.AddOrder(order);

            VerifySavedOnceWithSum(75m);
        }

        [Fact]
        public async Task AddOrder_ReturnsTheOrderAsReadBackFromTheRepository()
        {
            Order? result = await _service.AddOrder(CreateOrder(TestData.CreateOrderItem(BookId, 1)));

            Assert.Same(_reloadedOrder, result);
        }

        [Fact]
        public async Task AddOrder_MissingUser_ReturnsNullAndSavesNothing()
        {
            Order order = CreateOrder(TestData.CreateOrderItem(BookId, 1));
            order.UserId = MissingId;

            Assert.Null(await _service.AddOrder(order));
            VerifyNothingWasSaved();
        }

        [Fact]
        public async Task AddOrder_OneMissingProduct_ReturnsNullAndSavesNothing()
        {
            Order order = CreateOrder(TestData.CreateOrderItem(BookId, 1), TestData.CreateOrderItem(MissingId, 1));

            Assert.Null(await _service.AddOrder(order));
            VerifyNothingWasSaved();
        }

        [Fact]
        public async Task GetOrderById_ExistingOrder_ReturnsIt()
        {
            Assert.Same(_reloadedOrder, await _service.GetOrderById(NewOrderId));
        }

        [Fact]
        public async Task GetOrderById_MissingOrder_ReturnsNull()
        {
            Assert.Null(await _service.GetOrderById(MissingId));
        }
    }
}
