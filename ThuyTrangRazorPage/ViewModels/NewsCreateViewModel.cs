using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using BusinessObjects.Models;

namespace ThuyTrangRazorPage.ViewModels
{
    public class NewsCreateViewModel
    {
        // Dữ liệu bind từ form (các field của bài viết)
        public NewsArticle Article { get; set; } = new NewsArticle();

        // Danh sách danh mục để render menu đa cấp (Tag Helper)
        [ValidateNever]  // Không validate, chỉ dùng để hiển thị
        public IEnumerable<Category> Categories { get; set; } = Enumerable.Empty<Category>();

        // Constructor khởi tạo mặc định
        public NewsCreateViewModel()
        {
            Article = new NewsArticle
            {
                NewsStatus = true,
                CreatedDate = DateTime.Now,
                // Nếu bạn muốn mặc định CategoryId = 0 (chưa chọn) → không cần gán, để mặc định là 0
            };
        }
    }
}