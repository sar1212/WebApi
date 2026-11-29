using System;
using System.Collections.Generic;
using System.Text;
using Repositories;
using Entity;

namespace Services
{
    public interface ICategoryService
    {
        Task<Category> GetCategoryById(int id);
        Task<IEnumerable<Category>> GetAllCategories();
    }
}
