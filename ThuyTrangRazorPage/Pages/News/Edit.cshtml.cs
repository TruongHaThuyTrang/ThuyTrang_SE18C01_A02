using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using BusinessObjects.Models;
using Services;
using ThuyTrangRazorPage.Hubs;
using ThuyTrangRazorPage.Filters;
using System.Linq;

namespace ThuyTrangRazorPage.Pages.News
{
    [Authorize(RequiredRole = 1)]
    public class EditModel : PageModel
    {
        private readonly INewsArticleService _newsService;
        private readonly ICategoryService _categoryService;
        private readonly IHubContext<NewsHub> _hubContext;

        public EditModel(INewsArticleService newsService, ICategoryService categoryService, IHubContext<NewsHub> hubContext)
        {
            _newsService = newsService;
            _categoryService = categoryService;
            _hubContext = hubContext;
        }

        [BindProperty]
        public NewsArticle Article { get; set; } = default!;

        public IEnumerable<Category> Categories { get; set; } = default!;

        public IActionResult OnGet(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            // Lấy dữ liệu bài viết cũ
            Article = _newsService.GetNewsArticleById(id);
            if (Article == null) return NotFound();

            // Lấy danh mục cho dropdown
            var allCats = _categoryService.GetCategories();
            Categories = allCats.Where(c => c.ParentCategoryId == null).ToList();

            // Tìm tên danh mục hiện tại để hiển thị ra UI
            var currentCat = allCats.FirstOrDefault(c => c.CategoryId == Article.CategoryId);
            ViewData["CurrentCategoryName"] = currentCat != null ? currentCat.CategoryName : "-- Chọn danh mục --";

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Lấy bài cũ từ DB để gán các trường mới nhập từ form vào
            var updateArticle = _newsService.GetNewsArticleById(Article.NewsArticleId);
            if (updateArticle != null)
            {
                updateArticle.NewsTitle = Article.NewsTitle;
                updateArticle.Headline = Article.Headline;
                updateArticle.NewsContent = Article.NewsContent;
                updateArticle.CategoryId = Article.CategoryId;
                // updateArticle.ModifiedDate = DateTime.Now; // (Nếu DB của bạn có trường này)

                _newsService.UpdateNewsArticle(updateArticle);
            }

            // Bắn tín hiệu SignalR sau khi cập nhật thành công
            await _hubContext.Clients.All.SendAsync("ReceiveNewsUpdate");

            return RedirectToPage("./Index");
        }
    }
}