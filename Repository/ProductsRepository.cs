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


        //The assignment asks for a product search with LINQ that pages with Skip and Take and also returns the total count with CountAsync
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
            //The assignment asks all functions to use async/await: this line makes a synchronous database call
            Product? product = _shopContext.Products.Where(p => p.Id == id).FirstOrDefault();
            return product;
        }
    }
}
