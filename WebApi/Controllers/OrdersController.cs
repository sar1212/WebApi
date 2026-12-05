using AutoMapper;
using DTOs;
using Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrdersService _ordersService;
        private readonly IMapper _mapper;

        public OrdersController(IOrdersService ordersService, IMapper mapper)
        {
            _ordersService = ordersService;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDTOResponse>> Get(int id)
        {
            Order order = await _ordersService.GetOrderById(id);
            if (order == null)
                return NoContent();
            OrderDTOResponse orderDTO = _mapper.Map<OrderDTOResponse>(order);
            return Ok(orderDTO);
        }

        // POST api/<OrderController>
        [HttpPost]
        public async Task Post([FromBody] OrderDTORequest orderDTO)
        {
            Order order = _mapper.Map<Order>(orderDTO);
            await _ordersService.AddOrder(order);
        }
    }
}