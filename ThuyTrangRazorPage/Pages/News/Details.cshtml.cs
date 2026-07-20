using BusinessObjects.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Services;
using ThuyTrangRazorPage.Extensions;

namespace ThuyTrangRazorPage.Pages.News
{
    public class DetailsModel : PageModel
    {
        private readonly INewsArticleService _newsService;

        public DetailsModel(INewsArticleService newsService)
        {
            _newsService = newsService;
        }

        public NewsArticle Article { get; set; } = default!;
        public SystemAccount? CurrentAccount { get; set; }

        public IActionResult OnGet(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            // Lấy thông tin bài viết từ Service
            var article = _newsService.GetNewsArticleById(id);

            if (article == null)
            {
                return NotFound();
            }

            Article = article;

            // Lấy session để kiểm tra quyền hiển thị nút Edit
            CurrentAccount = HttpContext.Session.Get<SystemAccount>("ACCOUNT");

            return Page();
        }
    }
}