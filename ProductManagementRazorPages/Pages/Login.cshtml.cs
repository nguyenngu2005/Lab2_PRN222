using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BusinessObjects;
using Services;


namespace ProductManagementRazorPages.Pages
{
    public class LoginModel : PageModel
    {

        private IAccountService _accountService; // using Dependency Injection
        public LoginModel(IAccountService accountService)
        {
            _accountService = accountService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var loginId = HttpContext.Session.GetInt32("Account").ToString();
            if (!string.IsNullOrEmpty(loginId))
            {
                return RedirectToPage("/Products/Index");
            }
            return Page();
        }

        [BindProperty]
        public AccountMember AccountMember { get; set; } = default!;
        public string ErrorMessage { get; set; }

        // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD
        public async Task<IActionResult> OnPostAsync()
        {
            var loginId = HttpContext.Session.GetInt32("Account");
            if (loginId != null)
            {
                return RedirectToPage("/Products/Index");
            }

            var memberAccount = _accountService.GetAccountById(AccountMember.MemberId);

            // ĐÂY LÀ CHỖ CẦN SỬA: Bổ sung thêm điều kiện kiểm tra mật khẩu (!= AccountMember.MemberPassword)
            if (memberAccount == null || memberAccount.MemberPassword != AccountMember.MemberPassword)
            {
                ErrorMessage = "Sai tài khoản hoặc mật khẩu!";
                ModelState.AddModelError(string.Empty, ErrorMessage);
                return Page();
            }
            // Kiểm tra phân quyền
            else if (memberAccount.MemberRole == 1 || memberAccount.MemberRole == 2)
            {
                // Nhớ dùng .Value vì MemberRole của bạn đang là int?
                HttpContext.Session.SetInt32("Account", memberAccount.MemberRole.Value);
                return RedirectToPage("/Products/Index");
            }
            else
            {
                ErrorMessage = "Bạn không có quyền truy cập chức năng này!";
                ModelState.AddModelError(string.Empty, ErrorMessage);
                return Page();
            }
        }

    }
}
