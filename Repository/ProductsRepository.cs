using Entity;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class ProductsRepository : IProductsRepository
    {
        private readonly ShopContext _shopContext;

        public ProductsRepository(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }

        public async Task<ProductsPage> GetProducts(ProductFilter filter)
        {
            IQueryable<Product> filteredProducts = ApplyFilter(_shopContext.Products, filter);

            int totalCount = await filteredProducts.CountAsync();

            // Ordering also by Id keeps the paging stable when several products have the same price.
            List<Product> products = await filteredProducts
                .OrderBy(product => product.Price)
                .ThenBy(product => product.Id)
                .Skip((filter.Position - 1) * filter.Skip)
                .Take(filter.Skip)
                .Include(product => product.Category)
                .ToListAsync();

            return new ProductsPage { Products = products, TotalCount = totalCount };
        }

        public async Task<List<Product>> GetProductsByIds(IEnumerable<int> ids)
        {
            return await _shopContext.Products
                .Where(product => ids.Contains(product.Id))
                .ToListAsync();
        }

        public async Task<Product?> GetProductById(int id)
        {
            return await _shopContext.Products
                .Include(product => product.Category)
                .FirstOrDefaultAsync(product => product.Id == id);
        }

        private static IQueryable<Product> ApplyFilter(IQueryable<Product> products, ProductFilter filter)
        {
            if (!string.IsNullOrEmpty(filter.Desc))
                products = products.Where(product => product.Description.Contains(filter.Desc));

            if (filter.MinPrice != null)
                products = products.Where(product => product.Price >= filter.MinPrice);

            if (filter.MaxPrice != null)
                products = products.Where(product => product.Price <= filter.MaxPrice);

            if (filter.CategoryIds.Length > 0)
                products = products.Where(product => filter.CategoryIds.Contains(product.CategoryId));

            return products;
        }
    }
}
