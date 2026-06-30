using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Leafy.Data;
using Leafy.Models;

namespace Leafy.Controllers
{
    /// <summary>
    /// THÀNH VIÊN 4: Trang quản trị Admin (Dashboard, CRUD Categories, CRUD Products, Orders)
    /// </summary>
    // [Authorize(Roles = "Admin")] // TODO: THÀNH VIÊN 4 - Mở phân quyền này khi hệ thống Identity đã hoạt động ổn định.
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// GET: /Admin — Dashboard thống kê
        /// </summary>
        public async Task<IActionResult> Index()
        {
            // =================================================================================
            // TODO: THÀNH VIÊN 4 - Truy vấn số lượng thực tế từ Database để đưa ra thống kê.
            // Ví dụ: _context.Products.Count(), _context.Orders.Sum(o => o.TotalAmount),...
            // =================================================================================

            // Khung sườn Mockup thống kê
            ViewBag.TotalRevenue = 15450000; // 15.45M VND mockup
            ViewBag.TotalOrders = 42;
            ViewBag.TotalProducts = await _context.Products.CountAsync();
            ViewBag.TotalCategories = await _context.Categories.CountAsync();

            // Lấy danh sách 5 đơn hàng mới nhất (Mockup hoặc thật nếu có)
            var recentOrders = await _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .ToListAsync();

            return View(recentOrders);
        }

        /// <summary>
        /// GET: /Admin/Categories — Quản lý danh mục
        /// </summary>
        public async Task<IActionResult> Categories()
        {
            // =================================================================================
            // TODO: THÀNH VIÊN 4 - Tự lập trình các hàm CRUD (Create, Read, Update, Delete) Danh mục.
            // Viết các Action POST: CreateCategory, EditCategory, DeleteCategory,...
            // =================================================================================

            var categories = await _context.Categories.ToListAsync();
            return View(categories);
        }

        /// <summary>
        /// GET: /Admin/Products — Quản lý sản phẩm
        /// </summary>
        public async Task<IActionResult> Products()
        {
            // =================================================================================
            // TODO: THÀNH VIÊN 4 - Tự lập trình các hàm CRUD Sản phẩm & Quản lý Biến thể (Variants).
            // Viết các Action POST: CreateProduct, EditProduct, DeleteProduct,...
            // =================================================================================

            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductVariants)
                .ToListAsync();

            return View(products);
        }

        /// <summary>
        /// GET: /Admin/Orders — Quản lý đơn hàng
        /// </summary>
        public async Task<IActionResult> Orders()
        {
            // =================================================================================
            // TODO: THÀNH VIÊN 4 - Quản lý đơn hàng: Cập nhật trạng thái đơn hàng (Pending -> Shipping -> Delivered),
            // xem chi tiết đơn hàng, in hóa đơn...
            // =================================================================================

            var orders = await _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }
    }
}
