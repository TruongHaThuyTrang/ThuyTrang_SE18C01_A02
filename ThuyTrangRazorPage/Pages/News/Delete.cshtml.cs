using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using BusinessObjects.Models;
using Services;
using ThuyTrangRazorPage.Hubs;
using ThuyTrangRazorPage.Filters;

namespace ThuyTrangRazorPage.Pages.News
{
    [Authorize(RequiredRole = 1)]
    public class DeleteModel : PageModel
    {
        private readonly INewsArticleService _newsService;
        private readonly IHubContext<NewsHub> _hubContext;

        public DeleteModel(INewsArticleService newsService, IHubContext<NewsHub> hubContext)
        {
            _newsService = newsService;
            _hubContext = hubContext;
        }

        [BindProperty]
        public NewsArticle Article { get; set; } = default!;

        public IActionResult OnGet(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            // Lấy thông tin bài viết để hiển thị ra UI cho người dùng biết họ đang xóa bài nào
            Article = _newsService.GetNewsArticleById(id);

            if (Article == null) return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrEmpty(Article.NewsArticleId)) return NotFound();

            // Xóa bài viết khỏi cơ sở dữ liệu
            // Tên hàm DeleteNewsArticle này tùy thuộc vào cách bạn đặt trong Service
            _newsService.DeleteNewsArticle(Article.NewsArticleId);

            // Bắn tín hiệu cập nhật qua SignalR
            await _hubContext.Clients.All.SendAsync("ReceiveNewsUpdate");

            return RedirectToPage("./Index");
        }
    }
}