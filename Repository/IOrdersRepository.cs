using Entity;

namespace Repository
{
    public interface IOrdersRepository
    {
        Task<Order> AddOrder(Order order);
        Task<Order?> GetOrderById(int id);
    }
}
