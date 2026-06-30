using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Leafy.Data;
using Leafy.Models;

namespace Leafy.Controllers
{
    /// <summary>
    /// THÀNH VIÊN 2: Trang chủ, Danh sách sản phẩm, Chi tiết sản phẩm
    /// </summary>
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// GET: / — Trang chủ Leafy
        /// </summary>
        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories
                .Where(c => c.IsActive)
                .ToListAsync();

            var featuredProducts = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductVariants)
                .Include(p => p.ProductImages)
                .Where(p => p.IsActive && p.IsFeatured)
                .Take(8)
                .ToListAsync();

            ViewBag.Categories = categories;
            ViewBag.FeaturedProducts = featuredProducts;
            ViewBag.TotalProducts = await _context.Products.CountAsync(p => p.IsActive);
            ViewBag.TotalCategories = categories.Count;

            return View();
        }

        /// <summary>
        /// GET: /Home/Products — Danh sách sản phẩm với bộ lọc
        /// </summary>
        public async Task<IActionResult> Products(int? categoryId, string? search, string? careLevel)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductVariants)
                .Include(p => p.ProductImages)
                .Where(p => p.IsActive);

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(p => p.Name.Contains(search) || (p.Description != null && p.Description.Contains(search)));

            if (!string.IsNullOrEmpty(careLevel))
                query = query.Where(p => p.CareLevel == careLevel);

            var products = await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
            var categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();

            ViewBag.Categories = categories;
            ViewBag.CurrentCategory = categoryId;
            ViewBag.CurrentSearch = search;
            ViewBag.CurrentCareLevel = careLevel;

            return View(products);
        }

        /// <summary>
        /// GET: /Home/ProductDetail/5 — Chi tiết sản phẩm
        /// </summary>
        public async Task<IActionResult> ProductDetail(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductVariants)
                .Include(p => p.ProductImages)
                .Include(p => p.PlantDetail)
                .Include(p => p.Reviews).ThenInclude(r => r.User)
                .FirstOrDefaultAsync(p => p.ProductId == id && p.IsActive);

            if (product == null) return NotFound();

            return View(product);
        }

        public IActionResult About()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
