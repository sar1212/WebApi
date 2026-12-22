using Entity;
using Moq;
using Repository;
using Services;

namespace Tests.UnitTests
{
    public class ProductsServiceTests
    {
        private readonly Mock<IProductsRepository> _repository = new(MockBehavior.Strict);
        private readonly ProductsService _service;

        public ProductsServiceTests()
        {
            _service = new ProductsService(_repository.Object);
        }

        [Fact]
        public async Task GetProducts_PassesTheFilterAndReturnsThePage()
        {
            ProductFilter filter = new ProductFilter { Position = 2, Skip = 5 };
            ProductsPage page = new ProductsPage { TotalCount = 7 };
            _repository.Setup(repository => repository.GetProducts(filter)).ReturnsAsync(page);

            ProductsPage result = await _service.GetProducts(filter);

            Assert.Same(page, result);
        }

        [Fact]
        public async Task GetProductById_ExistingProduct_ReturnsIt()
        {
            Product product = TestData.CreateProduct(TestData.CreateCategory(), id: 5);
            _repository.Setup(repository => repository.GetProductById(5)).ReturnsAsync(product);

            Product? result = await _service.GetProductById(5);

            Assert.Same(product, result);
        }

        [Fact]
        public async Task GetProductById_MissingProduct_ReturnsNull()
        {
            _repository.Setup(repository => repository.GetProductById(99)).ReturnsAsync((Product?)null);

            Assert.Null(await _service.GetProductById(99));
        }
    }
}
