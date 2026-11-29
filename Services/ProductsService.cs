using Entity;
using System;
using System.Collections.Generic;
using System.Text;
using Repository;

namespace Services
{
    public class ProductsService: IProductsService
    {
        IProductsRepository _productsRepository;
        public ProductsService(IProductsRepository productsRepository)
        {
            _productsRepository = productsRepository;
        }
        public async Task<List<Product>> getProducts(int position, int skip, int minPrice, int maxPrice, string? desc, int?[] categoryIds)
        {
            return await _productsRepository.getProducts(position, skip, minPrice, maxPrice, desc, categoryIds);
        }
        public async Task<Product?> getProductById(int id)
        {
            return await _productsRepository.GetProduct(id);
        }
    }
}
