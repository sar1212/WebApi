using Entity;
using Moq;
using Moq.EntityFrameworkCore;
using Repository;

namespace Tests.UnitTests
{
    public class ProductsRepositoryTests
    {
        private const int MissingId = int.MaxValue;

        private readonly Category _books = TestData.CreateCategory("Books", id: 1);
        private readonly Category _games = TestData.CreateCategory("Games", id: 2);
        private readonly Mock<ShopContext> _mockContext = new();
        private readonly List<Product> _products;
        private readonly ProductsRepository _repository;

        public ProductsRepositoryTests()
        {
            // Listed in an order that differs from the price order.
            _products =
            [
                TestData.CreateProduct(_books, "Atlas", 30, "big red book", id: 1),
                TestData.CreateProduct(_books, "Diary", 10, "small blue book", id: 2),
                TestData.CreateProduct(_games, "Chess", 40, "wooden board", id: 3),
                TestData.CreateProduct(_games, "Cards", 20, "red deck", id: 4)
            ];
            _mockContext.Setup(context => context.Products).ReturnsDbSet(_products);
            _repository = new ProductsRepository(_mockContext.Object);
        }

        private static ProductFilter CreateFilter(int position = 1, int skip = 10)
        {
            return new ProductFilter { Position = position, Skip = skip };
        }

        private async Task AssertProducts(ProductFilter filter, params string[] expectedNames)
        {
            ProductsPage page = await _repository.GetProducts(filter);

            Assert.Equal(expectedNames, page.Products.Select(product => product.ProductName));
            Assert.Equal(expectedNames.Length, page.TotalCount);
        }

        [Fact]
        public async Task GetProducts_NoFilters_ReturnsAllOrderedByPrice()
        {
            // Arrange
            ProductFilter filter = CreateFilter();

            // Act and Assert
            await AssertProducts(filter, "Diary", "Cards", "Atlas", "Chess");
        }

        [Fact]
        public async Task GetProducts_MinPrice_IncludesTheLimit()
        {
            // Arrange
            ProductFilter filter = CreateFilter();
            filter.MinPrice = 30;

            // Act and Assert
            await AssertProducts(filter, "Atlas", "Chess");
        }

        [Fact]
        public async Task GetProducts_MaxPrice_IncludesTheLimit()
        {
            // Arrange
            ProductFilter filter = CreateFilter();
            filter.MaxPrice = 20;

            // Act and Assert
            await AssertProducts(filter, "Diary", "Cards");
        }

        [Fact]
        public async Task GetProducts_Desc_FindsTextInsideTheDescription()
        {
            // Arrange
            ProductFilter filter = CreateFilter();
            filter.Desc = "red";

            // Act and Assert
            await AssertProducts(filter, "Cards", "Atlas");
        }

        [Fact]
        public async Task GetProducts_EmptyDesc_DoesNotFilter()
        {
            // Arrange
            ProductFilter filter = CreateFilter();
            filter.Desc = "";

            // Act and Assert
            await AssertProducts(filter, "Diary", "Cards", "Atlas", "Chess");
        }

        [Fact]
        public async Task GetProducts_OneCategory_ReturnsOnlyItsProducts()
        {
            // Arrange
            ProductFilter filter = CreateFilter();
            filter.CategoryIds = [_games.Id];

            // Act and Assert
            await AssertProducts(filter, "Cards", "Chess");
        }

        [Fact]
        public async Task GetProducts_SeveralCategories_ReturnsTheProductsOfAllOfThem()
        {
            // Arrange
            _products.Add(TestData.CreateProduct(TestData.CreateCategory("Garden", id: 3), "Shovel", id: 5));
            ProductFilter filter = CreateFilter();
            filter.CategoryIds = [_books.Id, _games.Id];

            // Act and Assert
            await AssertProducts(filter, "Diary", "Cards", "Atlas", "Chess");
        }

        [Fact]
        public async Task GetProducts_AllFilters_ReturnsOnlyProductsThatMatchThemAll()
        {
            // Arrange
            ProductFilter filter = CreateFilter();
            filter.MinPrice = 15;
            filter.MaxPrice = 35;
            filter.Desc = "red";
            filter.CategoryIds = [_books.Id];

            // Act and Assert
            await AssertProducts(filter, "Atlas");
        }

        [Fact]
        public async Task GetProducts_NoMatch_ReturnsAnEmptyPage()
        {
            // Arrange
            ProductFilter filter = CreateFilter();
            filter.MinPrice = 1000;

            // Act and Assert
            await AssertProducts(filter);
        }

        [Theory]
        [InlineData(1, new[] { "Diary", "Cards", "Atlas" })]
        [InlineData(2, new[] { "Chess" })]
        [InlineData(3, new string[0])]
        public async Task GetProducts_Paging_ReturnsThePageAndCountsAllThePages(int position, string[] expectedNames)
        {
            // Arrange
            ProductFilter filter = CreateFilter(position, skip: 3);

            // Act
            ProductsPage page = await _repository.GetProducts(filter);

            // Assert
            Assert.Equal(expectedNames, page.Products.Select(product => product.ProductName));
            Assert.Equal(4, page.TotalCount);
        }

        [Fact]
        public async Task GetProducts_SamePrice_OrdersByIdSoEveryProductAppearsInOnePage()
        {
            // Arrange
            _products.Clear();
            _products.AddRange(
            [
                TestData.CreateProduct(_books, "Book 3", id: 3),
                TestData.CreateProduct(_books, "Book 1", id: 1),
                TestData.CreateProduct(_books, "Book 2", id: 2)
            ]);

            // Act
            ProductsPage firstPage = await _repository.GetProducts(CreateFilter(position: 1, skip: 2));
            ProductsPage secondPage = await _repository.GetProducts(CreateFilter(position: 2, skip: 2));

            // Assert
            Assert.Equal([1, 2], firstPage.Products.Select(product => product.Id));
            Assert.Equal([3], secondPage.Products.Select(product => product.Id));
        }

        [Fact]
        public async Task GetProductsByIds_ReturnsOnlyTheExistingRequestedProducts()
        {
            // Act
            List<Product> products = await _repository.GetProductsByIds([1, 3, MissingId]);

            // Assert
            Assert.Equal(["Atlas", "Chess"], products.Select(product => product.ProductName));
        }

        [Fact]
        public async Task GetProductsByIds_NoIds_ReturnsAnEmptyList()
        {
            // Act
            List<Product> products = await _repository.GetProductsByIds([]);

            // Assert
            Assert.Empty(products);
        }

        [Fact]
        public async Task GetProductById_ReturnsTheRequestedProduct()
        {
            // Act
            Product? product = await _repository.GetProductById(3);

            // Assert
            Assert.Same(_products[2], product);
        }

        [Fact]
        public async Task GetProductById_MissingProduct_ReturnsNull()
        {
            // Act
            Product? product = await _repository.GetProductById(MissingId);

            // Assert
            Assert.Null(product);
        }
    }
}
