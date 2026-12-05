using AutoMapper;
using DTOs;
using Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NLog;
using Services;
namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IMapper _mapper;
        public CategoryController(ICategoryService categoryService, IMapper mapper)
        {
            _categoryService = categoryService;
            _mapper = mapper;
        }

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Category>> Get(int id)
        {
            Category category = await _categoryService.GetCategoryById(id);
            if (category != null)
                return Ok(category);
            return NoContent();
        }
        // GET api/<UsersController>/5
        [HttpGet("")]
        public async Task<ActionResult<IEnumerable<CategoryDTO>>> GetAll()
        {
            IEnumerable<Category> categories = await _categoryService.GetAllCategories();
            if (categories == null)
                return NoContent();
            IEnumerable<CategoryDTO> categoriesDTO = _mapper.Map<IEnumerable<Category>, IEnumerable<CategoryDTO>>(categories);
            return Ok(categoriesDTO);
        }

    }
}
