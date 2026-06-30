using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Leafy.Models;

namespace Leafy.Controllers
{
    /// <summary>
    /// THÀNH VIÊN 1: Xử lý Đăng nhập, Đăng ký, Quên mật khẩu (API cho Auth Modal)
    /// </summary>
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        /// <summary>
        /// GET: /Account/Login — Chặn redirect mặc định và chuyển hướng về trang chủ để hiện popup
        /// </summary>
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            return RedirectToAction("Index", "Home", new { showLogin = true, returnUrl = returnUrl });
        }

        /// <summary>
        /// POST: /Account/Login — Đăng nhập qua AJAX sử dụng ASP.NET Core Identity
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Login(string Email, string Password, bool RememberMe = false)
        {
            // 1. Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                return Json(new { success = false, message = "Vui lòng nhập đầy đủ Email và Mật khẩu." });
            }

            // 2. Tìm User trong Database qua Email
            var user = await _userManager.FindByEmailAsync(Email.Trim());
            if (user == null)
            {
                return Json(new { success = false, message = "Email hoặc mật khẩu không đúng." });
            }

            // 3. Kiểm tra tài khoản có bị khóa / ngưng hoạt động không
            if (!user.IsActive)
            {
                return Json(new { success = false, message = "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ quản trị viên." });
            }

            // 4. Thực hiện đăng nhập qua SignInManager
            var result = await _signInManager.PasswordSignInAsync(user, Password, RememberMe, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                // 5. Kiểm tra role Admin để redirect phù hợp
                var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

                return Json(new
                {
                    success = true,
                    message = $"Đăng nhập thành công! Xin chào {user.FullName} 🌿",
                    isAdmin = isAdmin
                });
            }

            if (result.IsLockedOut)
            {
                return Json(new { success = false, message = "Tài khoản đã bị khóa tạm thời do đăng nhập sai nhiều lần. Vui lòng thử lại sau." });
            }

            return Json(new { success = false, message = "Email hoặc mật khẩu không đúng." });
        }

        /// <summary>
        /// POST: /Account/Register — Đăng ký tài khoản mới qua AJAX sử dụng ASP.NET Core Identity
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Register(string FullName, string Email, string PhoneNumber, string Password, string ConfirmPassword)
        {
            // 1. Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(FullName) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                return Json(new { success = false, message = "Vui lòng nhập đầy đủ thông tin bắt buộc (Họ tên, Email, Mật khẩu)." });
            }

            // 2. Kiểm tra mật khẩu xác nhận trùng khớp
            if (Password != ConfirmPassword)
            {
                return Json(new { success = false, message = "Mật khẩu xác nhận không khớp." });
            }

            // 3. Kiểm tra email đã tồn tại chưa
            var existingUser = await _userManager.FindByEmailAsync(Email.Trim());
            if (existingUser != null)
            {
                return Json(new { success = false, message = "Email này đã được đăng ký. Vui lòng sử dụng email khác hoặc đăng nhập." });
            }

            // 4. Tạo ApplicationUser mới
            var newUser = new ApplicationUser
            {
                UserName = Email.Trim(),
                Email = Email.Trim(),
                FullName = FullName.Trim(),
                PhoneNumber = PhoneNumber?.Trim(),
                EmailConfirmed = true,     // Bỏ qua xác nhận email cho đơn giản
                Role = "Customer",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            // 5. Tạo tài khoản trong Database qua Identity
            var result = await _userManager.CreateAsync(newUser, Password);

            if (result.Succeeded)
            {
                // 6. Gán role "Customer" cho tài khoản mới
                await _userManager.AddToRoleAsync(newUser, "Customer");

                return Json(new
                {
                    success = true,
                    message = "Đăng ký thành công! 🎉 Bạn có thể đăng nhập ngay bây giờ.",
                    email = newUser.Email
                });
            }

            // 7. Nếu tạo tài khoản thất bại, trả về danh sách lỗi chi tiết
            var errors = string.Join(" ", result.Errors.Select(e => TranslateIdentityError(e)));
            return Json(new { success = false, message = errors });
        }

        /// <summary>
        /// POST: /Account/ForgotPassword — Quên mật khẩu qua AJAX
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string Email)
        {
            if (string.IsNullOrWhiteSpace(Email))
            {
                return Json(new { success = false, message = "Vui lòng nhập Email." });
            }

            var user = await _userManager.FindByEmailAsync(Email.Trim());
            if (user == null)
            {
                // Không tiết lộ email có tồn tại hay không (bảo mật)
                return Json(new { success = true, message = $"Nếu email {Email} đã được đăng ký, hướng dẫn khôi phục mật khẩu đã được gửi. Vui lòng kiểm tra hộp thư." });
            }

            // Tạo token khôi phục mật khẩu (sẵn sàng cho tích hợp gửi email sau này)
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // TODO: Tích hợp gửi email thực tế chứa link reset password
            // Hiện tại chỉ trả thông báo thành công
            return Json(new { success = true, message = $"Hướng dẫn khôi phục mật khẩu đã được gửi đến {Email}. Vui lòng kiểm tra hộp thư (bao gồm cả thư mục Spam)." });
        }

        /// <summary>
        /// POST: /Account/Logout — Đăng xuất
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Dịch các thông báo lỗi Identity sang tiếng Việt
        /// </summary>
        private string TranslateIdentityError(IdentityError error)
        {
            return error.Code switch
            {
                "PasswordTooShort" => "Mật khẩu phải có ít nhất 6 ký tự.",
                "PasswordRequiresDigit" => "Mật khẩu phải chứa ít nhất 1 chữ số (0-9).",
                "PasswordRequiresLower" => "Mật khẩu phải chứa ít nhất 1 chữ cái thường (a-z).",
                "PasswordRequiresUpper" => "Mật khẩu phải chứa ít nhất 1 chữ cái hoa (A-Z).",
                "PasswordRequiresNonAlphanumeric" => "Mật khẩu phải chứa ít nhất 1 ký tự đặc biệt (!@#$...).",
                "DuplicateUserName" => "Email này đã được sử dụng.",
                "DuplicateEmail" => "Email này đã được đăng ký.",
                "InvalidEmail" => "Định dạng email không hợp lệ.",
                _ => error.Description
            };
        }
    }
}
