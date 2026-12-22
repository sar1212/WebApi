using Entity;
using Repository;

namespace Tests.IntegrationTests
{
    // The filters, the paging and the count run as SQL here, not as LINQ on a list.
    [Trait("Category", "Integration")]
    public class ProductsRepositoryIntegrationTests : IntegrationTestBase
    {
        private const int MissingId = int.MaxValue;

        private readonly Category _books = TestData.CreateCategory("Books");
        private readonly Category _games = TestData.CreateCategory("Games");
        private readonly ProductsRepository _repository;

        public ProductsRepositoryIntegrationTests(DatabaseFixture database) : base(database)
        {
            _repository = new ProductsRepository(Context);
        }

        // Saved in an order that differs from the price order.
        private async Task SaveProducts()
        {
            await Save(
                TestData.CreateProduct(_books, "Atlas", 30, "big red book"),
                TestData.CreateProduct(_books, "Diary", 10, "small blue book"),
                TestData.CreateProduct(_games, "Chess", 40, "wooden board"),
                TestData.CreateProduct(_games, "Cards", 20, "red deck"));
        }

        private static ProductFilter CreateFilter(int position = 1, int skip = 10)
        {
            return new ProductFilter { Position = position, Skip = skip };
        }

        [Fact]
        public async Task GetProducts_NoFilters_ReturnsAllOrderedByPriceWithTheirCategory()
        {
            // Arrange
            await SaveProducts();

            // Act
            ProductsPage page = await _repository.GetProducts(CreateFilter());

            // Assert
            Assert.Equal(["Diary", "Cards", "Atlas", "Chess"], page.Products.Select(product => product.ProductName));
            Assert.Equal(["Books", "Games", "Books", "Games"], page.Products.Select(product => product.Category?.CategoryName));
            Assert.Equal(4, page.TotalCount);
        }

        [Fact]
        public async Task GetProducts_AllFilters_ReturnsOnlyProductsThatMatchThemAll()
        {
            // Arrange
            await SaveProducts();
            ProductFilter filter = CreateFilter();
            filter.MinPrice = 20;
            filter.MaxPrice = 30;
            filter.Desc = "red";
            filter.CategoryIds = [_books.Id];

            // Act
            ProductsPage page = await _repository.GetProducts(filter);

            // Assert
            Assert.Equal("Atlas", Assert.Single(page.Products).ProductName);
            Assert.Equal(1, page.TotalCount);
        }

        [Fact]
        public async Task GetProducts_PriceRange_IncludesBothLimits()
        {
            // Arrange
            await SaveProducts();
            ProductFilter filter = CreateFilter();
            filter.MinPrice = 20;
            filter.MaxPrice = 30;

            // Act
            ProductsPage page = await _repository.GetProducts(filter);

            // Assert
            Assert.Equal(["Cards", "Atlas"], page.Products.Select(product => product.ProductName));
        }

        [Fact]
        public async Task GetProducts_MinPriceAboveMaxPrice_ReturnsAnEmptyPage()
        {
            // Arrange
            await SaveProducts();
            ProductFilter filter = CreateFilter();
            filter.MinPrice = 30;
            filter.MaxPrice = 20;

            // Act
            ProductsPage page = await _repository.GetProducts(filter);

            // Assert
            Assert.Empty(page.Products);
            Assert.Equal(0, page.TotalCount);
        }

        // SQL Server ignores letter case when it compares text, so the search does too.
        [Fact]
        public async Task GetProducts_DescInAnotherCase_FindsTheProducts()
        {
            // Arrange
            await SaveProducts();
            ProductFilter filter = CreateFilter();
            filter.Desc = "RED";

            // Act
            ProductsPage page = await _repository.GetProducts(filter);

            // Assert
            Assert.Equal(["Cards", "Atlas"], page.Products.Select(product => product.ProductName));
        }

        [Fact]
        public async Task GetProducts_SeveralCategories_ReturnsTheProductsOfAllOfThem()
        {
            // Arrange
            await SaveProducts();
            await Save(TestData.CreateProduct(TestData.CreateCategory("Garden"), "Shovel"));
            ProductFilter filter = CreateFilter();
            filter.CategoryIds = [_books.Id, _games.Id];

            // Act
            ProductsPage page = await _repository.GetProducts(filter);

            // Assert
            Assert.Equal(["Diary", "Cards", "Atlas", "Chess"], page.Products.Select(product => product.ProductName));
        }

        [Theory]
        [InlineData(1, new[] { "Diary", "Cards", "Atlas" })]
        [InlineData(2, new[] { "Chess" })]
        [InlineData(3, new string[0])]
        public async Task GetProducts_Paging_ReturnsThePageAndCountsAllThePages(int position, string[] expectedNames)
        {
            // Arrange
            await SaveProducts();

            // Act
            ProductsPage page = await _repository.GetProducts(CreateFilter(position, skip: 3));

            // Assert
            Assert.Equal(expectedNames, page.Products.Select(product => product.ProductName));
            Assert.Equal(4, page.TotalCount);
        }

        [Fact]
        public async Task GetProductsByIds_ReturnsOnlyTheExistingRequestedProducts()
        {
            // Arrange
            Product atlas = TestData.CreateProduct(_books, "Atlas");
            Product chess = TestData.CreateProduct(_games, "Chess");
            await Save(atlas, chess, TestData.CreateProduct(_games, "Cards"));

            // Act
            List<Product> products = await _repository.GetProductsByIds([atlas.Id, chess.Id, MissingId]);

            // Assert
            Assert.Equal(["Atlas", "Chess"], products.Select(product => product.ProductName).Order());
        }

        [Fact]
        public async Task GetProductById_ReturnsTheProductWithItsCategory()
        {
            // Arrange
            Product atlas = TestData.CreateProduct(_books, "Atlas", 30.5, "big red book");
            await Save(atlas, TestData.CreateProduct(_games, "Chess"));

            // Act
            Product? product = await _repository.GetProductById(atlas.Id);

            // Assert
            Assert.NotNull(product);
            Assert.Equal("Atlas", product.ProductName);
            Assert.Equal(30.5, product.Price);
            Assert.Equal("big red book", product.Description);
            Assert.Equal("Books", product.Category?.CategoryName);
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
