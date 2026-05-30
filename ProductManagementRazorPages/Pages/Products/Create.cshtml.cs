using BusinessObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Services;
using SignalRLab;
using System.Threading.Tasks; // Bắt buộc phải có thư viện này để dùng Task

namespace ProductManagementRazorPages.Pages.Products
{
    public class CreateModel : PageModel
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IHubContext<SignalRServer> _hubContext;

        // Tiêm HubContext vào hàm tạo
        public CreateModel(IProductService productService, ICategoryService categoryService, IHubContext<SignalRServer> hubContext)
        {
            _productService = productService;
            _categoryService = categoryService;
            _hubContext = hubContext;
        }

        public IActionResult OnGet()
        {
            ViewData["CategoryId"] = new SelectList(_categoryService.GetCategories(), "CategoryId", "CategoryId");
            return Page();
        }

        [BindProperty]
        public Product Product { get; set; } = default!;

        // QUAN TRỌNG: Phải đổi thành async Task<IActionResult> OnPostAsync để dùng được SignalR
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid || Product == null)
            {
                ViewData["CategoryId"] = new SelectList(_categoryService.GetCategories(), "CategoryId", "CategoryName");
                return Page();
            }

            // Gọi hàm SaveProduct từ Service của bạn
            _productService.SaveProduct(Product);

            // BẮN TÍN HIỆU: Thông báo cho tất cả client đang kết nối tải lại danh sách
            await _hubContext.Clients.All.SendAsync("LoadAllItems");

            return RedirectToPage("./Index");
        }
    }
}