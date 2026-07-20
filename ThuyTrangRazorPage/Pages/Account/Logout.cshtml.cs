using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ThuyTrangRazorPage.Pages.Account
{
    public class LogoutModel : PageModel
    {
        // ĐỔI TÊN HÀM THÀNH OnPostAsync
        public async Task<IActionResult> OnPostAsync()
        {
            // 1. Xóa Session mang tên "ACCOUNT"
            HttpContext.Session.Remove("ACCOUNT");

            // (Tùy chọn thêm): Dọn dẹp sạch sẽ toàn bộ Session hiện tại
            HttpContext.Session.Clear();

            // 2. Đăng xuất khỏi hệ thống Cookie
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // 3. Đá người dùng về trang Login
            return RedirectToPage("/Account/Login");
        }
    }
}