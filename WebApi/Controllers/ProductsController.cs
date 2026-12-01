using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services;
using Entity;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ILogger<UsersController> _logger;
        private readonly IProductsService _productsService;
        public ProductsController(ILogger<UsersController> logger, IProductsService productsService)
        {
            _logger = logger;
            _productsService = productsService;
        }


        // GET: api/<ProductController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> Get([FromQuery]int position, [FromQuery] int skip, [FromQuery] int minPrice, [FromQuery] int maxPrice, [FromQuery] string? desc, [FromQuery] int?[] categoryIds)
        {
            IEnumerable<Product> products = await _productsService.getProducts(position, skip, minPrice, maxPrice, desc, categoryIds);
            if (products == null)
                return NotFound();
            return Ok(products);
        }




        // GET api/<ProductController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> Get([FromQuery] int id)
        {
            Product product = await _productsService.getProductById(id);
            if (product == null)
                return NotFound();
            return Ok(product);
        }

        // POST api/<ProductController>
        [HttpPost]
        //The assignment asks all functions to use async/await: return Task<List<Product>> and await ToListAsync()
        public void Post([FromBody] string value)
        {

        }

        // PUT api/<ProductController>/5
        [HttpPut("{id}")]
        //The assignment asks PUT to return Ok(): change void to IActionResult and return Ok() at the end
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ProductController>/5
        [HttpDelete("{id}")]
        //The assignment asks all functions to use async/await: return Task<List<Product>> and await ToListAsync()
        public void Delete(int id)
        {
        }
    }
}
