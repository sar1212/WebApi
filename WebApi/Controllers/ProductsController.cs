using AutoMapper;
using DTOs;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductsService _productsService;
        private readonly IMapper _mapper;

        public ProductsController(IProductsService productsService, IMapper mapper)
        {
            _productsService = productsService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<ProductsPageDTO>> Get([FromQuery] ProductFilterDTO filterDTO)
        {
            ProductFilter filter = _mapper.Map<ProductFilter>(filterDTO);
            ProductsPage page = await _productsService.GetProducts(filter);
            return Ok(_mapper.Map<ProductsPageDTO>(page));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDTOResponse>> Get(int id)
        {
            Product? product = await _productsService.GetProductById(id);
            if (product == null)
                return NotFound();

            return Ok(_mapper.Map<ProductDTOResponse>(product));
        }
    }
}
