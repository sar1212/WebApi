using Entity;

namespace Repository
{
    public interface IProductsRepository
    {
        Task<ProductsPage> GetProducts(ProductFilter filter);
        Task<List<Product>> GetProductsByIds(IEnumerable<int> ids);
        Task<Product?> GetProductById(int id);
    }
}
