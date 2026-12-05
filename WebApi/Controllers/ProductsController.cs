using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services;
using Entity;
using AutoMapper;
using DTOs;
namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ILogger<UsersController> _logger;
        private readonly IProductsService _productsService;
        private readonly IMapper _mapper;
        public ProductsController(ILogger<UsersController> logger, IProductsService productsService, IMapper mapper)
        {
            _logger = logger;
            _productsService = productsService;
            _mapper = mapper;
        }


        // GET: api/<ProductController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDTOResponse>>> Get([FromQuery]int position, [FromQuery] int skip, [FromQuery] int minPrice, [FromQuery] int maxPrice, [FromQuery] string? desc, [FromQuery] int?[] categoryIds)
        {

            IEnumerable<Product> products = await _productsService.getProducts(position, skip, minPrice, maxPrice, desc, categoryIds);
            if (products == null)
                return NoContent();
            IEnumerable<ProductDTOResponse> productDTO = _mapper.Map<IEnumerable<ProductDTOResponse>>(products);
            return Ok(productDTO);
        }




        // GET api/<ProductController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> Get([FromQuery] int id)
        {
            Product product = await _productsService.getProductById(id);
            if (product == null)
                return NoContent();
            ProductDTOResponse productDTO = _mapper.Map<ProductDTOResponse>(product);
            return Ok(product);
        }

    }
}
