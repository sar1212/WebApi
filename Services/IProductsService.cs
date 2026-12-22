using Entity;

namespace Services
{
    public interface IProductsService
    {
        Task<ProductsPage> GetProducts(ProductFilter filter);
        Task<Product?> GetProductById(int id);
    }
}
