using DTOs;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using WebApi.Controllers;

namespace Tests.UnitTests
{
    public class ProductsControllerTests
    {
        private static readonly ProductDTOResponse BookDTO = new(5, "Book", "Books", 12.5m, "Description", "image.png");

        private readonly Mock<IProductsService> _service = new();
        private readonly ProductsController _controller;
        private ProductFilter? _receivedFilter;

        public ProductsControllerTests()
        {
            _service.Setup(service => service.GetProducts(It.IsAny<ProductFilter>()))
                .Callback((ProductFilter filter) => _receivedFilter = filter)
                .ReturnsAsync(new ProductsPage { Products = [CreateBook()], TotalCount = 42 });
            _controller = new ProductsController(_service.Object, ControllerTestHelpers.CreateMapper());
        }

        private static Product CreateBook()
        {
            return TestData.CreateProduct(TestData.CreateCategory("Books"), "Book", price: 12.5, id: 5);
        }

        [Fact]
        public async Task Get_ReturnsThePageAndTheTotalCount()
        {
            ProductsPageDTO page = ControllerTestHelpers.AssertOk(await _controller.Get(new ProductFilterDTO()));

            Assert.Equal(42, page.TotalCount);
            Assert.Equal(BookDTO, Assert.Single(page.Products));
        }

        [Fact]
        public async Task Get_PassesEveryFilterToTheService()
        {
            await _controller.Get(new ProductFilterDTO
            {
                Position = 3,
                Skip = 15,
                MinPrice = 10,
                MaxPrice = 90,
                Desc = "red",
                CategoryIds = [1, 2]
            });

            Assert.NotNull(_receivedFilter);
            Assert.Equal(3, _receivedFilter.Position);
            Assert.Equal(15, _receivedFilter.Skip);
            Assert.Equal(10, _receivedFilter.MinPrice);
            Assert.Equal(90, _receivedFilter.MaxPrice);
            Assert.Equal("red", _receivedFilter.Desc);
            Assert.Equal([1, 2], _receivedFilter.CategoryIds);
        }

        [Fact]
        public async Task Get_NoFilters_AsksForTheFirstPageWithoutFiltering()
        {
            await _controller.Get(new ProductFilterDTO());

            Assert.NotNull(_receivedFilter);
            Assert.Equal(1, _receivedFilter.Position);
            Assert.Equal(20, _receivedFilter.Skip);
            Assert.Null(_receivedFilter.MinPrice);
            Assert.Null(_receivedFilter.MaxPrice);
            Assert.Null(_receivedFilter.Desc);
            Assert.Empty(_receivedFilter.CategoryIds);
        }

        [Fact]
        public async Task GetById_ExistingProduct_ReturnsItWithItsCategoryName()
        {
            _service.Setup(service => service.GetProductById(5)).ReturnsAsync(CreateBook());

            Assert.Equal(BookDTO, ControllerTestHelpers.AssertOk(await _controller.Get(5)));
        }

        [Fact]
        public async Task GetById_MissingProduct_ReturnsNotFound()
        {
            _service.Setup(service => service.GetProductById(99)).ReturnsAsync((Product?)null);

            Assert.IsType<NotFoundResult>((await _controller.Get(99)).Result);
        }
    }
}
