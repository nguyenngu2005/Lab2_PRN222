using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ProductManagementRazorPages.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        // Đổi kiểu trả về từ void thành IActionResult để có thể dùng lệnh Redirect
        public IActionResult OnGet()
        {
            // Điều hướng người dùng thẳng vào trang quản lý Sản phẩm.
            // Nếu người dùng chưa đăng nhập, code kiểm tra Session ở trang Sản phẩm sẽ lập tức đẩy họ về trang Login.
            return RedirectToPage("/Products/Index");
        }
    }
}