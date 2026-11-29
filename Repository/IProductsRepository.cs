using Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public interface IProductsRepository
    {
        Task<List<Product>> getProducts(int position, int skip, int minPrice, int maxPrice, string? desc, int?[] categoryIds);
        Task<Product?> GetProduct(int id);

    }
}
