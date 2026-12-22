using Entity;

namespace Services
{
    public interface IOrdersService
    {
        /// <summary>Returns null when the user or one of the products does not exist.</summary>
        Task<Order?> AddOrder(Order order);
        Task<Order?> GetOrderById(int id);
    }
}
