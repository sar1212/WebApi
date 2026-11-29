using Entity;
using Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public interface IProductsService
    {
      Task<List<Product>> getProducts(int position, int skip, int minPrice, int maxPrice, string? desc, int?[] categoryIds);
        Task<Product?> getProductById(int id);
    }
}
