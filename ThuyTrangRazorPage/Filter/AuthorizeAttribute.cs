using BusinessObjects.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ThuyTrangRazorPage.Extensions; // Đảm bảo đúng namespace Extensions của bạn

namespace ThuyTrangRazorPage.Filters
{
    // Sử dụng IPageFilter để hoạt động với Razor Pages
    public class AuthorizeAttribute : ResultFilterAttribute, IPageFilter
    {
        public int RequiredRole { get; set; }

        public void OnPageHandlerSelected(PageHandlerSelectedContext context)
        {
            // Không cần xử lý ở đây
        }

        // Phương thức này chạy TRƯỚC KHI Page Handler thực thi (tương đương OnActionExecuting)
        public void OnPageHandlerExecuting(PageHandlerExecutingContext context)
        {
            // 1. Lấy thông tin tài khoản từ Session
            var account = context.HttpContext.Session.Get<SystemAccount>("ACCOUNT");

            // 2. Kiểm tra chưa đăng nhập
            if (account == null)
            {
                // Chuyển hướng về trang Login trong Razor Pages
                context.Result = new RedirectToPageResult("/Login");
                return;
            }

            // 3. Kiểm tra Role (Ví dụ: RequiredRole = 1 là Admin)
            if (RequiredRole > 0 && account.AccountRole != RequiredRole)
            {
                // Đối với Razor Pages, chúng ta lấy PageModel để dùng TempData
                if (context.HandlerInstance is PageModel pageModel)
                {
                    pageModel.TempData["ErrorMessage"] = "Bạn không có quyền truy cập vào trang này.";
                }

                // Chuyển hướng về trang chủ Index
                context.Result = new RedirectToPageResult("/Index");
            }
        }

        public void OnPageHandlerExecuted(PageHandlerExecutedContext context)
        {
            // Không cần xử lý ở đây
        }
    }
}