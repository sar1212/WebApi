using AutoMapper;
using DTOs;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private const string UnknownUserOrProductMessage = "The user or one of the products does not exist";

        private readonly IOrdersService _ordersService;
        private readonly IMapper _mapper;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(IOrdersService ordersService, IMapper mapper, ILogger<OrdersController> logger)
        {
            _ordersService = ordersService;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrderDTOResponse>> Get(int id)
        {
            Order? order = await _ordersService.GetOrderById(id);
            if (order == null)
                return NotFound();

            return Ok(_mapper.Map<OrderDTOResponse>(order));
        }

        [HttpPost]
        public async Task<ActionResult<OrderDTOResponse>> Post([FromBody] OrderDTORequest orderDTORequest)
        {
            Order order = _mapper.Map<Order>(orderDTORequest);
            Order? createdOrder = await _ordersService.AddOrder(order);
            if (createdOrder == null)
                return BadRequest(UnknownUserOrProductMessage);

            _logger.LogInformation("Added order {OrderId} for user {UserId}", createdOrder.Id, createdOrder.UserId);
            OrderDTOResponse orderDTOResponse = _mapper.Map<OrderDTOResponse>(createdOrder);
            return CreatedAtAction(nameof(Get), new { id = orderDTOResponse.Id }, orderDTOResponse);
        }
    }
}
