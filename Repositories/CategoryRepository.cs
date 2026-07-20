using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;
using BusinessObjects.Models;
namespace Repositories
{
    public class CategoryRepository: ICategoryRepository
    {
        private readonly CategoryDAO _dao;
        public CategoryRepository(CategoryDAO dao)
        {
            _dao = dao;
        }
        public List<Category> GetCategories() => _dao.GetCategories();
        public Category? GetCategoryById(short id) => _dao.GetCategoryById(id);
        public void AddCategory(Category category) => _dao.AddCategory(category);
        public void UpdateCategory(Category category) => _dao.UpdateCategory(category);
        public void DeleteCategory(short id) => _dao.DeleteCategory(id);
    }
}
