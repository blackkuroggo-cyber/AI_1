using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Leafy.Data;
using Leafy.Models;

namespace Leafy.Controllers
{
    /// <summary>
    /// THÀNH VIÊN 3: Giỏ hàng, Thanh toán, Đặt hàng
    /// </summary>
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        /// <summary>
        /// GET: /Cart — Xem giỏ hàng (Sử dụng dữ liệu giả lập để hiển thị giao diện mẫu)
        /// </summary>
        public async Task<IActionResult> Index()
        {
            // =================================================================================
            // TODO: THÀNH VIÊN 3 - Tự viết logic lấy Giỏ hàng thực tế từ cơ sở dữ liệu
            // Gợi ý: Lấy UserId hiện tại qua _userManager, tìm giỏ hàng của user đó trong _context.Carts
            // bao gồm CartItems, ProductVariant và Product.
            // =================================================================================

            // PHẦN KHUNG SƯỜN MẪU: Trả về một giỏ hàng mockup nếu database trống
            var user = await _userManager.GetUserAsync(User);
            Cart? cart = null;

            if (user != null)
            {
                cart = await _context.Carts
                    .Include(c => c.CartItems)
                        .ThenInclude(ci => ci.ProductVariant)
                            .ThenInclude(pv => pv!.Product)
                    .FirstOrDefaultAsync(c => c.UserId == user.Id);
            }

            // Nếu chưa đăng nhập hoặc giỏ hàng trống, tạo dữ liệu Mockup để hiển thị mẫu giao diện đẹp mắt
            if (cart == null || cart.CartItems == null || !cart.CartItems.Any())
            {
                cart = new Cart
                {
                    CartId = 9999,
                    CreatedAt = DateTime.UtcNow,
                    CartItems = new List<CartItem>
                    {
                        new CartItem
                        {
                            CartItemId = 1,
                            Quantity = 2,
                            ProductVariant = new ProductVariant
                            {
                                VariantId = 1,
                                SKU = "KIMTIEN-S-WHT",
                                Price = 100000,
                                DiscountPrice = 90000,
                                Product = new Product { Name = "Cây Kim Tiền", BasePrice = 120000 }
                            }
                        },
                        new CartItem
                        {
                            CartItemId = 2,
                            Quantity = 1,
                            ProductVariant = new ProductVariant
                            {
                                VariantId = 2,
                                SKU = "LUOIHO-S-BLK",
                                Price = 80000,
                                Product = new Product { Name = "Cây Lưỡi Hổ", BasePrice = 85000 }
                            }
                        }
                    }
                };
            }

            return View(cart);
        }

        /// <summary>
        /// POST: /Cart/AddToCart — Thêm sản phẩm vào giỏ
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AddToCart(int variantId, int quantity = 1)
        {
            // =================================================================================
            // TODO: THÀNH VIÊN 3 - Tự viết logic thêm sản phẩm vào giỏ hàng thực tế
            // Gợi ý: Kiểm tra đăng nhập, tìm hoặc tạo mới Cart cho User, kiểm tra xem Variant đã
            // có trong CartItem chưa. Nếu có thì cộng dồn số lượng, chưa có thì tạo CartItem mới.
            // =================================================================================

            TempData["Message"] = $"Đã thêm sản phẩm (ID: {variantId}, SL: {quantity}) vào giỏ hàng giả lập! 🛒";
            return RedirectToAction("Index");
        }

        /// <summary>
        /// POST: /Cart/UpdateQuantity — Cập nhật số lượng
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
        {
            // =================================================================================
            // TODO: THÀNH VIÊN 3 - Tự viết logic cập nhật số lượng hoặc xóa CartItem nếu SL <= 0
            // =================================================================================

            TempData["Message"] = $"Đã cập nhật số lượng mục {cartItemId} thành {quantity} (Giả lập).";
            return RedirectToAction("Index");
        }

        /// <summary>
        /// POST: /Cart/RemoveItem — Xóa sản phẩm khỏi giỏ
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> RemoveItem(int cartItemId)
        {
            // =================================================================================
            // TODO: THÀNH VIÊN 3 - Tự viết logic xóa mục sản phẩm khỏi giỏ hàng
            // =================================================================================

            TempDivMessage("Đã xóa sản phẩm khỏi giỏ hàng giả lập.");
            return RedirectToAction("Index");
        }

        /// <summary>
        /// GET: /Cart/Checkout — Trang thanh toán
        /// </summary>
        public async Task<IActionResult> Checkout()
        {
            // =================================================================================
            // TODO: THÀNH VIÊN 3 - Tự viết logic chuẩn bị thông tin thanh toán từ giỏ hàng và địa chỉ
            // =================================================================================

            var user = await _userManager.GetUserAsync(User);
            
            // Giả lập danh sách địa chỉ mẫu
            var mockAddresses = new List<UserAddress>
            {
                new UserAddress
                {
                    AddressId = 1,
                    ReceiverName = user?.FullName ?? "Khách Hàng Mẫu",
                    PhoneNumber = user?.PhoneNumber ?? "0901234567",
                    Province = "TP. Hồ Chí Minh",
                    District = "Quận 1",
                    Ward = "Phường Bến Nghé",
                    Street = "123 Đồng Khởi",
                    IsDefault = true
                }
            };

            // Tạo mockup cart để hiển thị thông tin hóa đơn
            var mockCart = new Cart
            {
                CartItems = new List<CartItem>
                {
                    new CartItem
                    {
                        Quantity = 2,
                        ProductVariant = new ProductVariant
                        {
                            Price = 100000,
                            DiscountPrice = 90000,
                            Product = new Product { Name = "Cây Kim Tiền" }
                        }
                    }
                }
            };

            ViewBag.Cart = mockCart;
            ViewBag.Addresses = mockAddresses;
            ViewBag.User = user ?? new ApplicationUser { FullName = "Khách Hàng Chưa Đăng Nhập", Email = "guest@leafy.vn" };

            return View();
        }

        /// <summary>
        /// POST: /Cart/PlaceOrder — Đặt hàng
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> PlaceOrder(string ReceiverName, string PhoneNumber, string ShippingAddress, string PaymentMethod, string? CouponCode)
        {
            // =================================================================================
            // TODO: THÀNH VIÊN 3 - Tự viết logic xử lý đặt hàng:
            // 1. Tính tổng tiền, áp mã Coupon thực tế (nếu có).
            // 2. Tạo bản ghi Order mới với mã đơn hàng dạng ORD-xxxx.
            // 3. Chuyển các CartItems thành các bản ghi OrderDetail tương ứng.
            // 4. Lưu lịch sử đơn hàng vào OrderStatusHistory.
            // 5. Xóa các mặt hàng trong giỏ hàng CartItem của User.
            // =================================================================================

            // Giả lập tạo Order thành công và chuyển hướng sang trang Success
            var mockOrderId = 12345;
            TempData["SuccessOrderCode"] = $"ORD-MOCK-{DateTime.Now:yyyyMMdd}-99";
            
            return RedirectToAction("Success", new { orderId = mockOrderId });
        }

        /// <summary>
        /// GET: /Cart/Success — Trang đặt hàng thành công
        /// </summary>
        public IActionResult Success(int orderId)
        {
            // =================================================================================
            // TODO: THÀNH VIÊN 3 - Tự viết logic lấy thông tin đơn hàng vừa đặt thành công để hiển thị hóa đơn
            // =================================================================================

            // Khung sườn mockup hiển thị thông tin hóa đơn
            var orderCode = TempData["SuccessOrderCode"] as string ?? "ORD-MOCK-DEFAULT";
            
            var mockOrder = new Order
            {
                OrderId = orderId,
                OrderCode = orderCode,
                ReceiverName = "Khách Hàng Mẫu",
                PhoneNumber = "0901234567",
                ShippingAddress = "123 Đồng Khởi, Phường Bến Nghé, Quận 1, TP. Hồ Chí Minh",
                PaymentMethod = "COD",
                TotalAmount = 180000,
                DiscountAmount = 10000,
                ShippingFee = 30000,
                OrderDate = DateTime.UtcNow,
                OrderDetails = new List<OrderDetail>
                {
                    new OrderDetail
                    {
                        Quantity = 2,
                        UnitPrice = 100000,
                        DiscountPrice = 90000,
                        ProductVariant = new ProductVariant
                        {
                            Product = new Product { Name = "Cây Kim Tiền" }
                        }
                    }
                }
            };

            return View(mockOrder);
        }

        private void TempDivMessage(string message)
        {
            TempData["Message"] = message;
        }
    }
}
