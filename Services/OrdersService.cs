using Entity;
using Repository;

namespace Services
{
    public class OrdersService : IOrdersService
    {
        private readonly IOrdersRepository _ordersRepository;
        private readonly IProductsRepository _productsRepository;
        private readonly IUsersRepository _usersRepository;

        public OrdersService(
            IOrdersRepository ordersRepository,
            IProductsRepository productsRepository,
            IUsersRepository usersRepository)
        {
            _ordersRepository = ordersRepository;
            _productsRepository = productsRepository;
            _usersRepository = usersRepository;
        }

        public async Task<Order?> AddOrder(Order order)
        {
            if (await _usersRepository.GetUserById(order.UserId) == null)
                return null;

            Dictionary<int, decimal> pricesByProductId = await GetPricesByProductId(order.OrderItems);
            if (order.OrderItems.Any(item => !pricesByProductId.ContainsKey(item.ProductId)))
                return null;

            order.OrderSum = order.OrderItems.Sum(item => pricesByProductId[item.ProductId] * item.Quantity);
            Order createdOrder = await _ordersRepository.AddOrder(order);

            // Read again so that the returned order also includes its products.
            return await _ordersRepository.GetOrderById(createdOrder.Id);
        }

        public async Task<Order?> GetOrderById(int id)
        {
            return await _ordersRepository.GetOrderById(id);
        }

        private async Task<Dictionary<int, decimal>> GetPricesByProductId(IEnumerable<OrderItem> orderItems)
        {
            List<int> productIds = orderItems.Select(item => item.ProductId).Distinct().ToList();
            List<Product> products = await _productsRepository.GetProductsByIds(productIds);
            return products.ToDictionary(product => product.Id, product => (decimal)product.Price);
        }
    }
}
