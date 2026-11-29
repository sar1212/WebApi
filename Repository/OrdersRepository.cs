using System.ComponentModel.DataAnnotations;
using Entity;

namespace Repository
{
    public class OrdersRepository: IOrdersRepository
    {
        ShopContext _shopContext;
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

    }
}