using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class CategoryDAO
    {
        private readonly FunewsManagementContext _context;
        public CategoryDAO(FunewsManagementContext context)
        {
            _context = context;
        }
        public List<Category> GetCategories()
        {
            try
            {
                //return _context.Categories.ToList();
                var allCategories = _context.Categories.ToList();

                var categoryMap = allCategories.ToDictionary(c => c.CategoryId);

                var rootCategories = new List<Category>();

                foreach (var category in allCategories) {
                    if (category.ParentCategoryId.HasValue)
                    {
                        if (categoryMap.TryGetValue(category.ParentCategoryId.Value, out var parentCategory))
                        {
                            parentCategory.InverseParentCategory.Add(category);
                        }
                    }
                    else
                    {
                        rootCategories.Add(category);
                    }

                   
                }
                return rootCategories;
            }
            catch (Exception ex)
            {
                // ĐẶT BREAKPOINT Ở DÒNG NÀY
                Console.WriteLine(ex.ToString()); // In lỗi ra cửa sổ Output
                throw; // Ném lại lỗi để chương trình vẫn crash như cũ
            }
        }
        public Category? GetCategoryById(short id)
        {
            return _context.Categories.Find(id);
        }

        public void AddCategory(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
        }

        public void UpdateCategory(Category category)
        {
            _context.Entry(category).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteCategory(short id)
        {
            var category = _context.Categories.Find(id);
            if (category != null)
            {
                // KIỂM TRA LOGIC XÓA ĐẶC BIỆT
                // Đếm xem có bao nhiêu bài viết đang sử dụng category này
                var newsCount = _context.NewsArticles.Count(na => na.CategoryId == id);

                // Nếu không có bài viết nào sử dụng, thì mới cho phép xóa
                if (newsCount == 0)
                {
                    _context.Categories.Remove(category);
                    _context.SaveChanges();
                }
                else
                {
                    // Nếu có, ném ra một Exception để báo lỗi
                    throw new Exception("Cannot delete this category because it is being used by one or more news articles.");
                }
            }
        }

    }
}
