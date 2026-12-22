using Entity;
using Moq;
using Moq.EntityFrameworkCore;
using Repository;

namespace Tests.UnitTests
{
    public class CategoryRepositoryTests
    {
        private const int MissingId = int.MaxValue;

        private readonly Mock<ShopContext> _mockContext = new();
        private readonly CategoryRepository _repository;

        public CategoryRepositoryTests()
        {
            _repository = new CategoryRepository(_mockContext.Object);
        }

        private void SetCategories(params Category[] categories)
        {
            _mockContext.Setup(context => context.Categories).ReturnsDbSet(categories);
        }

        [Fact]
        public async Task GetCategories_ReturnsAllTheCategories()
        {
            // Arrange
            SetCategories(TestData.CreateCategory("Books", id: 1), TestData.CreateCategory("משחקים", id: 2));

            // Act
            List<Category> categories = await _repository.GetCategories();

            // Assert
            Assert.Equal(["Books", "משחקים"], categories.Select(category => category.CategoryName));
        }

        [Fact]
        public async Task GetCategories_EmptyTable_ReturnsAnEmptyList()
        {
            // Arrange
            SetCategories();

            // Act
            List<Category> categories = await _repository.GetCategories();

            // Assert
            Assert.Empty(categories);
        }

        [Fact]
        public async Task GetCategoryById_ReturnsTheRequestedCategory()
        {
            // Arrange
            Category games = TestData.CreateCategory("Games", id: 2);
            SetCategories(TestData.CreateCategory("Books", id: 1), games);

            // Act
            Category? category = await _repository.GetCategoryById(2);

            // Assert
            Assert.Same(games, category);
        }

        [Fact]
        public async Task GetCategoryById_MissingCategory_ReturnsNull()
        {
            // Arrange
            SetCategories(TestData.CreateCategory("Books", id: 1));

            // Act
            Category? category = await _repository.GetCategoryById(MissingId);

            // Assert
            Assert.Null(category);
        }
    }
}
