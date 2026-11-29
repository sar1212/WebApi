using System.Text.Json;
using Entity;
using Repository;

namespace Services
{
    public class OrdersService : IOrdersService
    {

        IOrdersRepository _ordersRepository;
        public OrdersService(IOrdersRepository ordersRepository)
        {
            _ordersRepository = ordersRepository;
        }

        public async Task<Order> AddOrder(Order order)
        {
            return await _ordersRepository.AddOrder(order);

        }
    }
}
