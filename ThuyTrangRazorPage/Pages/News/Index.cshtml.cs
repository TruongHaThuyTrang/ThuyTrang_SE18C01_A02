using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BusinessObjects.Models;
using Services;
using ThuyTrangRazorPage.Extensions; // Đảm bảo đúng namespace Extension của bạn

namespace ThuyTrangRazorPage.Pages.News
{
    public class IndexModel : PageModel
    {
        private readonly INewsArticleService _newsService;
        private readonly ICategoryService _categoryService;

        public IndexModel(INewsArticleService newsService, ICategoryService categoryService)
        {
            _newsService = newsService;
            _categoryService = categoryService;
        }

        public IEnumerable<NewsArticle> NewsArticles { get; set; } = default!;
        public IEnumerable<Category> CategoryTree { get; set; } = default!;
        public SystemAccount? CurrentAccount { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SearchQuery { get; set; }

        [BindProperty(SupportsGet = true)]
        public short? CategoryId { get; set; }

        public void OnGet()
        {
            CurrentAccount = HttpContext.Session.Get<SystemAccount>("ACCOUNT");

            // Lấy tất cả danh mục và bao gồm cả danh mục con (InverseParentCategory)
            // Giả sử service của bạn đã xử lý nạp các cấp con
            var allCategories = _categoryService.GetCategories();

            // Chỉ lấy Root Categories (không có cha) để truyền vào TagHelper
            CategoryTree = allCategories.Where(c => c.ParentCategoryId == null).ToList();

            NewsArticles = _newsService.GetNewsArticles(SearchQuery, CategoryId, true);
        }
    }
}