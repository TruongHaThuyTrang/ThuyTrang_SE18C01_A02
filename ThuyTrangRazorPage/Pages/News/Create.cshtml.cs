using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using BusinessObjects.Models;
using Services;
using ThuyTrangRazorPage.Hubs; // Nhớ check đúng namespace Hub
using Microsoft.AspNetCore.Mvc.Rendering;
using ThuyTrangRazorPage.Filters;

namespace ThuyTrangRazorPage.Pages.News
{
    [Authorize(RequiredRole = 1)]
    public class CreateModel : PageModel
    {
        private readonly INewsArticleService _newsService;
        private readonly ICategoryService _categoryService;
        private readonly IHubContext<NewsHub> _hubContext;

        public CreateModel(INewsArticleService newsService, ICategoryService categoryService, IHubContext<NewsHub> hubContext)
        {
            _newsService = newsService;
            _categoryService = categoryService;
            _hubContext = hubContext;
        }

        [BindProperty]
        public NewsArticle Article { get; set; } = default!;

        public IEnumerable<Category> Categories { get; set; } = default!;

        public IActionResult OnGet()
        {
            // Lấy danh mục đệ quy cho TagHelper
            var allCats = _categoryService.GetCategories();
            Categories = allCats.Where(c => c.ParentCategoryId == null).ToList();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Tạo ID mới nếu nó là string/GUID
            Article.NewsArticleId = Guid.NewGuid().ToString().Substring(0, 20);

            Article.CreatedDate = DateTime.Now;
            Article.NewsStatus = true;

            _newsService.AddNewsArticle(Article);

            // SignalR...
            await _hubContext.Clients.All.SendAsync("ReceiveNewsUpdate");

            return RedirectToPage("./Index");
        }
    }
}