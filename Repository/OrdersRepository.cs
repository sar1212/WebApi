using Entity;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class OrdersRepository : IOrdersRepository
    {
        private readonly ShopContext _shopContext;

        public OrdersRepository(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }

        public async Task<Order> AddOrder(Order order)
        {
            await _shopContext.Orders.AddAsync(order);
            await _shopContext.SaveChangesAsync();
            return order;
        }

        public async Task<Order?> GetOrderById(int id)
        {
            return await _shopContext.Orders
                .Include(order => order.OrderItems)
                .ThenInclude(orderItem => orderItem.Product)
                .FirstOrDefaultAsync(order => order.Id == id);
        }
    }
}
