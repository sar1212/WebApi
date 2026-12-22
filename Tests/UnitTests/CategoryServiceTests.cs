using Entity;
using Moq;
using Repository;
using Services;

namespace Tests.UnitTests
{
    public class CategoryServiceTests
    {
        private readonly Mock<ICategoryRepository> _repository = new(MockBehavior.Strict);
        private readonly CategoryService _service;

        public CategoryServiceTests()
        {
            _service = new CategoryService(_repository.Object);
        }

        [Fact]
        public async Task GetCategories_ReturnsTheRepositoryCategories()
        {
            List<Category> categories = [TestData.CreateCategory("Books"), TestData.CreateCategory("Games")];
            _repository.Setup(repository => repository.GetCategories()).ReturnsAsync(categories);

            List<Category> result = await _service.GetCategories();

            Assert.Same(categories, result);
        }

        [Fact]
        public async Task GetCategoryById_ExistingCategory_ReturnsIt()
        {
            Category category = TestData.CreateCategory(id: 5);
            _repository.Setup(repository => repository.GetCategoryById(5)).ReturnsAsync(category);

            Category? result = await _service.GetCategoryById(5);

            Assert.Same(category, result);
        }

        [Fact]
        public async Task GetCategoryById_MissingCategory_ReturnsNull()
        {
            _repository.Setup(repository => repository.GetCategoryById(99)).ReturnsAsync((Category?)null);

            Assert.Null(await _service.GetCategoryById(99));
        }
    }
}
