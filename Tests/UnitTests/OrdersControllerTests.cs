using DTOs;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Services;
using WebApi.Controllers;

namespace Tests.UnitTests
{
    public class OrdersControllerTests
    {
        private const int OrderId = 100;
        private static readonly DateTime OrderDate = new(2026, 12, 21);

        private readonly Mock<IOrdersService> _service = new();
        private readonly OrdersController _controller;

        public OrdersControllerTests()
        {
            _controller = new OrdersController(
                _service.Object, ControllerTestHelpers.CreateMapper(), NullLogger<OrdersController>.Instance);
        }

        private static Order CreateSavedOrder()
        {
            Product book = TestData.CreateProduct(TestData.CreateCategory(), "Book", id: 10);
            return new Order
            {
                Id = OrderId,
                UserId = 1,
                Date = OrderDate,
                OrderSum = 50,
                OrderItems = [new OrderItem { Id = 3, ProductId = 10, Product = book, Quantity = 2 }]
            };
        }

        private static OrderDTORequest CreateRequest()
        {
            return new OrderDTORequest(1, OrderDate, [new OrderItemDTORequest(10, 2)]);
        }

        private static void AssertSavedOrder(OrderDTOResponse order)
        {
            Assert.Equal(OrderId, order.Id);
            Assert.Equal(1, order.UserId);
            Assert.Equal(OrderDate, order.Date);
            Assert.Equal(50, order.OrderSum);
            Assert.Equal(new OrderItemDTOResponse(3, 10, "Book", 2), Assert.Single(order.OrderItems));
        }

        [Fact]
        public async Task Get_ExistingOrder_ReturnsItWithItsItems()
        {
            _service.Setup(service => service.GetOrderById(OrderId)).ReturnsAsync(CreateSavedOrder());

            AssertSavedOrder(ControllerTestHelpers.AssertOk(await _controller.Get(OrderId)));
        }

        [Fact]
        public async Task Get_MissingOrder_ReturnsNotFound()
        {
            _service.Setup(service => service.GetOrderById(99)).ReturnsAsync((Order?)null);

            Assert.IsType<NotFoundResult>((await _controller.Get(99)).Result);
        }

        [Fact]
        public async Task Post_ValidOrder_ReturnsCreatedWithTheSavedOrder()
        {
            _service.Setup(service => service.AddOrder(It.IsAny<Order>())).ReturnsAsync(CreateSavedOrder());

            ActionResult<OrderDTOResponse> result = await _controller.Post(CreateRequest());

            AssertSavedOrder(ControllerTestHelpers.AssertCreated(result, OrderId));
        }

        [Fact]
        public async Task Post_PassesTheRequestDetailsToTheService()
        {
            Order? receivedOrder = null;
            _service.Setup(service => service.AddOrder(It.IsAny<Order>()))
                .Callback((Order order) => receivedOrder = order)
                .ReturnsAsync(CreateSavedOrder());

            await _controller.Post(CreateRequest());

            Assert.NotNull(receivedOrder);
            Assert.Equal(1, receivedOrder.UserId);
            Assert.Equal(OrderDate, receivedOrder.Date);
            OrderItem item = Assert.Single(receivedOrder.OrderItems);
            Assert.Equal(10, item.ProductId);
            Assert.Equal(2, item.Quantity);
        }

        [Fact]
        public async Task Post_MissingUserOrProduct_ReturnsBadRequest()
        {
            _service.Setup(service => service.AddOrder(It.IsAny<Order>())).ReturnsAsync((Order?)null);

            Assert.IsType<BadRequestObjectResult>((await _controller.Post(CreateRequest())).Result);
        }
    }
}
