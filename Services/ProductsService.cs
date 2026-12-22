using Entity;
using Repository;

namespace Services
{
    public class ProductsService : IProductsService
    {
        private readonly IProductsRepository _productsRepository;

        public ProductsService(IProductsRepository productsRepository)
        {
            _productsRepository = productsRepository;
        }

        public async Task<ProductsPage> GetProducts(ProductFilter filter)
        {
            return await _productsRepository.GetProducts(filter);
        }

        public async Task<Product?> GetProductById(int id)
        {
            return await _productsRepository.GetProductById(id);
        }
    }
}
