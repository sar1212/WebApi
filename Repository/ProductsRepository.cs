using Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class ProductsRepository : IProductsRepository
    {
        ShopContext _shopContext;
        public ProductsRepository(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }


        public async Task<List<Product>> getProducts(int position, int skip, int minPrice, int maxPrice, string? desc, int?[] categoryIds)
        {
            var query = _shopContext.Products.Where(product =>
            (desc == null ? (true) : (product.Description.Contains(desc)))
            && ((minPrice == null) ? (true) : (product.Price >= minPrice))
            && ((maxPrice == null) ? (true) : (product.Price <= maxPrice))
            && ((categoryIds.Length == 0) ? (true) : (categoryIds.Contains(product.CategoryId)))).
            OrderBy(product => product.Price);

            Console.WriteLine(query.ToQueryString());
            List<Product> products = await query.Skip((position - 1) * skip).Take(skip).Include(product => product.Category).ToListAsync();
            return products;
        }
        public async Task<Product?> GetProduct(int id)
        {
            Product? product =await _shopContext.Products.Where(p => p.Id == id).FirstOrDefaultAsync();
            return product;
        }
    }
}
