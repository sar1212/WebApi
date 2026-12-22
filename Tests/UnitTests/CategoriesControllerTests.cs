using DTOs;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using WebApi.Controllers;

namespace Tests.UnitTests
{
    public class CategoriesControllerTests
    {
        private readonly Mock<ICategoryService> _service = new();
        private readonly CategoriesController _controller;

        public CategoriesControllerTests()
        {
            _controller = new CategoriesController(_service.Object, ControllerTestHelpers.CreateMapper());
        }

        [Fact]
        public async Task Get_ReturnsAllTheCategories()
        {
            _service.Setup(service => service.GetCategories())
                .ReturnsAsync([TestData.CreateCategory("Books", id: 1), TestData.CreateCategory("Games", id: 2)]);

            IEnumerable<CategoryDTO> categories = ControllerTestHelpers.AssertOk(await _controller.Get());

            Assert.Equal([new CategoryDTO(1, "Books"), new CategoryDTO(2, "Games")], categories);
        }

        [Fact]
        public async Task Get_NoCategories_ReturnsOkWithAnEmptyList()
        {
            _service.Setup(service => service.GetCategories()).ReturnsAsync([]);

            Assert.Empty(ControllerTestHelpers.AssertOk(await _controller.Get()));
        }

        [Fact]
        public async Task GetById_ExistingCategory_ReturnsIt()
        {
            _service.Setup(service => service.GetCategoryById(1)).ReturnsAsync(TestData.CreateCategory("Books", id: 1));

            Assert.Equal(new CategoryDTO(1, "Books"), ControllerTestHelpers.AssertOk(await _controller.Get(1)));
        }

        [Fact]
        public async Task GetById_MissingCategory_ReturnsNotFound()
        {
            _service.Setup(service => service.GetCategoryById(99)).ReturnsAsync((Category?)null);

            Assert.IsType<NotFoundResult>((await _controller.Get(99)).Result);
        }
    }
}
