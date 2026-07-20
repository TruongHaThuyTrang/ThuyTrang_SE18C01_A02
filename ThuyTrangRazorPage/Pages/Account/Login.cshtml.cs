using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using BusinessObjects.Models;
using Services;
using ThuyTrangRazorPage.ViewModels; // Sử dụng Namespace bạn cung cấp
using ThuyTrangRazorPage.Extensions;       // Đảm bảo bạn đã có file SessionExtensions.cs

namespace ThuyTrangRazorPage.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly ISystemAccountService _accountService;
        private readonly IConfiguration _configuration;

        public LoginModel(ISystemAccountService accountService, IConfiguration configuration)
        {
            _accountService = accountService;
            _configuration = configuration;
        }

        // Bind dữ liệu từ Form vào ViewModel
        [BindProperty]
        public LoginViewModel Input { get; set; } = default!;

        // GET: Hiển thị trang đăng nhập
        public IActionResult OnGet()
        {
            // Nếu đã đăng nhập, đẩy về trang chủ
            if (HttpContext.Session.Get<SystemAccount>("ACCOUNT") != null)
            {
                return RedirectToPage("/Index");
            }
            return Page();
        }

        // POST: Xử lý đăng nhập bằng Email/Password (Handler mặc định)
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var adminEmail = _configuration["AdminAccount:Email"];
            var adminPassword = _configuration["AdminAccount:Password"];
            SystemAccount? accountToLogin = null;

            // 1. Kiểm tra Admin từ appsettings.json
            if (Input.Email.Equals(adminEmail, StringComparison.OrdinalIgnoreCase)
                && Input.Password == adminPassword)
            {
                accountToLogin = new SystemAccount
                {
                    AccountId = 0,
                    AccountName = "Default Admin",
                    AccountEmail = adminEmail,
                    AccountRole = 0 // Admin
                };
            }
            else
            {
                // 2. Kiểm tra tài khoản trong Database
                accountToLogin = _accountService.CheckLogin(Input.Email, Input.Password);
            }

            if (accountToLogin != null)
            {
                HttpContext.Session.Set<SystemAccount>("ACCOUNT", accountToLogin);
                return RedirectToPage("/Index");
            }

            // Nếu sai thông tin
            ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không chính xác.");
            return Page();
        }

        // POST: Gọi yêu cầu đăng nhập Google (Named Handler)
        public IActionResult OnPostExternalLogin()
        {
            var properties = new AuthenticationProperties
            {
                RedirectUri = Url.Page("./Login", pageHandler: "GoogleResponse")
            };
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        // GET: Xử lý kết quả trả về từ Google (Named Handler)
        public async Task<IActionResult> OnGetGoogleResponse()
        {
            var result = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            if (!result.Succeeded) return RedirectToPage("./Login");

            var googleEmail = result.Principal.FindFirstValue(ClaimTypes.Email);
            var googleName = result.Principal.FindFirstValue(ClaimTypes.Name) ?? googleEmail?.Split('@')[0];

            if (string.IsNullOrEmpty(googleEmail))
            {
                TempData["Error"] = "Không lấy được email từ Google.";
                return RedirectToPage("./Login");
            }

            var adminEmail = _configuration["AdminAccount:Email"];
            SystemAccount? accountToLogin = null;

            if (googleEmail.Equals(adminEmail, StringComparison.OrdinalIgnoreCase))
            {
                accountToLogin = new SystemAccount { AccountId = 0, AccountName = "Admin (Google)", AccountEmail = adminEmail, AccountRole = 0 };
            }
            else
            {
                accountToLogin = _accountService.GetAccountByEmail(googleEmail);
                if (accountToLogin == null)
                {
                    // Tự động đăng ký nếu chưa có trong DB
                    var newAccount = new SystemAccount
                    {
                        AccountName = googleName!,
                        AccountEmail = googleEmail,
                        AccountRole = 1, // Staff/User
                        AccountPassword = Guid.NewGuid().ToString().Substring(0, 8)
                    };
                    _accountService.AddAccount(newAccount);
                    accountToLogin = newAccount;
                }
            }

            HttpContext.Session.Set<SystemAccount>("ACCOUNT", accountToLogin);
            return RedirectToPage("/Index");
        }
    }
}