using Entity;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ShopContext _shopContext;

        public CategoryRepository(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }

        public async Task<List<Category>> GetCategories()
        {
            return await _shopContext.Categories.ToListAsync();
        }

        public async Task<Category?> GetCategoryById(int id)
        {
            return await _shopContext.Categories.FirstOrDefaultAsync(category => category.Id == id);
        }
    }
}
