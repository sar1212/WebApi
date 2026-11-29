using Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : Controller
    {
        private readonly IOrdersService _ordersService;

        public OrdersController(IOrdersService ordersService)
        {
            _ordersService = ordersService;
        }

        [HttpPost("addOrder")]
        public async Task<ActionResult<Order>> PostAddOrder([FromBody] Order order)
        {
            Order addedOrder = await _ordersService.AddOrder(order);
            return Ok(addedOrder);
        }   
    }
}

