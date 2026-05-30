using System.Collections.Generic;
using Microsoft.AspNetCore.Http; // Bắt buộc phải có để đọc được Session
using Microsoft.AspNetCore.Mvc;  // Bắt buộc phải có để dùng IActionResult và RedirectToPage
using Microsoft.AspNetCore.Mvc.RazorPages;
using BusinessObjects;
using Services;

namespace ProductManagementRazorPages.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly IProductService _productService;

        public IndexModel(IProductService productService)
        {
            _productService = productService;
        }

        public IList<Product> Product { get; set; } = default!;

        // Đổi từ "void" sang "IActionResult" để web có thể thực hiện lệnh chuyển hướng trang
        public IActionResult OnGet()
        {
            // 1. Kiểm tra Session xem người dùng đã đăng nhập chưa
            // LƯU Ý: Chữ "Account" ở đây phải TÊN GIỐNG HỆT với cái tên bạn dùng để lưu Session lúc xử lý hàm Login nhé!
            var account = HttpContext.Session.GetString("Account");

            // Nếu dữ liệu trả về rỗng -> Chưa đăng nhập
            if (string.IsNullOrEmpty(account))
            {
                // 2. "Đá" người dùng về lại trang Login
                // (Đảm bảo bạn có file Login.cshtml nằm trực tiếp trong thư mục Pages)
                return RedirectToPage("/Login");
            }

            // 3. Nếu Session hợp lệ (đã đăng nhập), thì cho phép lấy danh sách sản phẩm
            Product = _productService.GetAllProducts();

            // Cho phép hiển thị trang danh sách (Index.cshtml)
            return Page();
        }
    }
}