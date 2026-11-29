
using Entity;
using Microsoft.EntityFrameworkCore;
using Repository;
using System;
using System.Collections.Generic;
using System.Text;
namespace Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        ShopContext _shopContext;
        public CategoryRepository(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }
        public async Task<IEnumerable<Category>> GetCategories()
        {
            IEnumerable<Category> categories = await _shopContext.Categories.ToListAsync();
            return categories;
        }
        public async Task<Category> GetCategoryById(int id)
        {
            Category category = await _shopContext.Categories.FindAsync(id);
            return category;
        }
    }
}