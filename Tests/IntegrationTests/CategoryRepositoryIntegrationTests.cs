using Entity;
using Repository;

namespace Tests.IntegrationTests
{
    [Trait("Category", "Integration")]
    public class CategoryRepositoryIntegrationTests : IntegrationTestBase
    {
        private const int MissingId = int.MaxValue;

        private readonly CategoryRepository _repository;

        public CategoryRepositoryIntegrationTests(DatabaseFixture database) : base(database)
        {
            _repository = new CategoryRepository(Context);
        }

        [Fact]
        public async Task GetCategories_ReturnsAllTheCategories()
        {
            // Arrange
            await Save(TestData.CreateCategory("Books"), TestData.CreateCategory("משחקים"));

            // Act
            List<Category> categories = await _repository.GetCategories();

            // Assert
            Assert.Equal(["Books", "משחקים"], categories.Select(category => category.CategoryName).Order(StringComparer.Ordinal));
        }

        [Fact]
        public async Task GetCategoryById_ReturnsTheRequestedCategory()
        {
            // Arrange
            Category games = TestData.CreateCategory("Games");
            await Save(TestData.CreateCategory("Books"), games);

            // Act
            Category? category = await _repository.GetCategoryById(games.Id);

            // Assert
            Assert.Equal("Games", category?.CategoryName);
        }

        [Fact]
        public async Task GetCategoryById_MissingCategory_ReturnsNull()
        {
            // Act
            Category? category = await _repository.GetCategoryById(MissingId);

            // Assert
            Assert.Null(category);
        }
    }
}
