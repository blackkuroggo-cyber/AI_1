/* ============================================================
   THÀNH VIÊN 1: JavaScript điều khiển Auth Modal & AJAX
   ============================================================ */

// 1. Mở Modal Đăng nhập / Đăng ký / Quên mật khẩu
function openAuthModal(tabName = 'login') {
    const overlay = document.getElementById('authOverlay');
    if (overlay) {
        overlay.classList.add('active');
        switchAuthTab(tabName);
    }
}

// 2. Đóng Modal
function closeAuthModal() {
    const overlay = document.getElementById('authOverlay');
    if (overlay) {
        overlay.classList.remove('active');
        // Clear message và inputs
        document.getElementById('authMsg').innerHTML = '';
        document.getElementById('authMsg').className = 'auth-msg';
    }
}

// 3. Chuyển đổi giữa các tab
function switchAuthTab(tabName) {
    // Ẩn tất cả các form
    const forms = document.querySelectorAll('.auth-form');
    forms.forEach(f => f.classList.remove('active'));

    // Bỏ kích hoạt các tab button
    const tabs = document.querySelectorAll('.auth-tab');
    tabs.forEach(t => t.classList.remove('active'));

    // Hiển thị form được chọn
    const activeForm = document.getElementById(tabName + 'Form');
    if (activeForm) {
        activeForm.classList.add('active');
    }

    // Xóa thông báo cũ khi chuyển tab
    const msgDiv = document.getElementById('authMsg');
    if (msgDiv) {
        msgDiv.innerHTML = '';
        msgDiv.className = 'auth-msg';
    }

    // Thiết lập tiêu đề/subtitle
    const title = document.getElementById('authTitle');
    const subtitle = document.getElementById('authSubtitle');

    if (tabName === 'login') {
        document.querySelector('.auth-tab:nth-child(1)').classList.add('active');
        title.innerText = 'Chào mừng đến Leafy 🌿';
        subtitle.innerText = 'Đăng nhập để trải nghiệm mua sắm tuyệt vời';
    } else if (tabName === 'register') {
        document.querySelector('.auth-tab:nth-child(2)').classList.add('active');
        title.innerText = 'Tạo tài khoản mới 🌿';
        subtitle.innerText = 'Tham gia cộng đồng yêu cây cảnh Leafy';
    } else if (tabName === 'forgot') {
        title.innerText = 'Khôi phục mật khẩu 🔒';
        subtitle.innerText = 'Nhận hướng dẫn khôi phục qua email';
    }
}

// 4. Kiểm tra URL khi load trang để tự động bật popup nếu có showLogin=true
document.addEventListener('DOMContentLoaded', function () {
    const urlParams = new URLSearchParams(window.location.search);
    if (urlParams.get('showLogin') === 'true') {
        openAuthModal('login');
        // Xóa query param để khi reload lại không tự mở
        const cleanUrl = window.location.protocol + "//" + window.location.host + window.location.pathname;
        window.history.replaceState({ path: cleanUrl }, '', cleanUrl);
    }
});

// =================================================================================
// Hàm tiện ích: Bật/tắt trạng thái loading cho button
// =================================================================================
function setButtonLoading(btnId, isLoading, originalText) {
    const btn = document.getElementById(btnId);
    if (!btn) return;

    if (isLoading) {
        btn.disabled = true;
        btn.dataset.originalText = btn.innerHTML;
        btn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Đang xử lý...';
        btn.style.opacity = '0.7';
    } else {
        btn.disabled = false;
        btn.innerHTML = btn.dataset.originalText || originalText || 'Gửi';
        btn.style.opacity = '1';
    }
}

// =================================================================================
// ĐĂNG NHẬP — Gửi AJAX lên /Account/Login
// =================================================================================
function handleLogin(event) {
    event.preventDefault();
    const form = document.getElementById('loginForm');
    const formData = new FormData(form);
    const msgDiv = document.getElementById('authMsg');

    // Validation phía client
    const email = formData.get('Email');
    const password = formData.get('Password');
    if (!email || !password) {
        msgDiv.className = 'auth-msg error';
        msgDiv.innerText = 'Vui lòng nhập đầy đủ Email và Mật khẩu.';
        return false;
    }

    // Hiệu ứng loading
    setButtonLoading('loginBtn', true);
    msgDiv.className = 'auth-msg info';
    msgDiv.innerText = 'Đang đăng nhập...';

    fetch('/Account/Login', {
        method: 'POST',
        body: formData
    })
    .then(response => response.json())
    .then(data => {
        setButtonLoading('loginBtn', false);

        if (data.success) {
            msgDiv.className = 'auth-msg success';
            msgDiv.innerText = data.message;
            // Chuyển hướng sau 1 giây
            setTimeout(() => {
                if (data.isAdmin) {
                    window.location.href = '/Admin';
                } else {
                    window.location.reload();
                }
            }, 1000);
        } else {
            msgDiv.className = 'auth-msg error';
            msgDiv.innerText = data.message;
        }
    })
    .catch(error => {
        setButtonLoading('loginBtn', false);
        msgDiv.className = 'auth-msg error';
        msgDiv.innerText = 'Có lỗi xảy ra kết nối hệ thống. Vui lòng thử lại.';
        console.error('Login error:', error);
    });

    return false;
}

// =================================================================================
// ĐĂNG KÝ — Gửi AJAX lên /Account/Register
// =================================================================================
function handleRegister(event) {
    event.preventDefault();
    const form = document.getElementById('registerForm');
    const formData = new FormData(form);
    const msgDiv = document.getElementById('authMsg');

    // Validation phía client
    const fullName = formData.get('FullName');
    const email = formData.get('Email');
    const password = formData.get('Password');
    const confirmPassword = formData.get('ConfirmPassword');

    if (!fullName || !email || !password) {
        msgDiv.className = 'auth-msg error';
        msgDiv.innerText = 'Vui lòng nhập đầy đủ Họ tên, Email và Mật khẩu.';
        return false;
    }

    if (password !== confirmPassword) {
        msgDiv.className = 'auth-msg error';
        msgDiv.innerText = 'Mật khẩu xác nhận không khớp.';
        return false;
    }

    if (password.length < 6) {
        msgDiv.className = 'auth-msg error';
        msgDiv.innerText = 'Mật khẩu phải có ít nhất 6 ký tự.';
        return false;
    }

    // Hiệu ứng loading
    setButtonLoading('registerBtn', true);
    msgDiv.className = 'auth-msg info';
    msgDiv.innerText = 'Đang xử lý đăng ký...';

    fetch('/Account/Register', {
        method: 'POST',
        body: formData
    })
    .then(response => response.json())
    .then(data => {
        setButtonLoading('registerBtn', false);

        if (data.success) {
            msgDiv.className = 'auth-msg success';
            msgDiv.innerText = data.message;

            // Tự động điền email vào form login và chuyển sang tab login sau 2 giây
            setTimeout(() => {
                const loginEmailInput = document.getElementById('loginEmail');
                if (loginEmailInput && data.email) {
                    loginEmailInput.value = data.email;
                }
                switchAuthTab('login');
                // Hiển thị thông báo gợi ý ở tab login
                const loginMsg = document.getElementById('authMsg');
                loginMsg.className = 'auth-msg success';
                loginMsg.innerText = 'Đăng ký thành công! Hãy nhập mật khẩu để đăng nhập.';
            }, 1500);
        } else {
            msgDiv.className = 'auth-msg error';
            msgDiv.innerText = data.message;
        }
    })
    .catch(error => {
        setButtonLoading('registerBtn', false);
        msgDiv.className = 'auth-msg error';
        msgDiv.innerText = 'Có lỗi xảy ra kết nối hệ thống. Vui lòng thử lại.';
        console.error('Register error:', error);
    });

    return false;
}

// =================================================================================
// QUÊN MẬT KHẨU — Gửi AJAX lên /Account/ForgotPassword
// =================================================================================
function handleForgotPassword(event) {
    event.preventDefault();
    const form = document.getElementById('forgotForm');
    const formData = new FormData(form);
    const msgDiv = document.getElementById('authMsg');

    const email = formData.get('Email');
    if (!email) {
        msgDiv.className = 'auth-msg error';
        msgDiv.innerText = 'Vui lòng nhập Email.';
        return false;
    }

    msgDiv.className = 'auth-msg info';
    msgDiv.innerText = 'Đang gửi yêu cầu...';

    fetch('/Account/ForgotPassword', {
        method: 'POST',
        body: formData
    })
    .then(response => response.json())
    .then(data => {
        if (data.success) {
            msgDiv.className = 'auth-msg success';
            msgDiv.innerText = data.message;
        } else {
            msgDiv.className = 'auth-msg error';
            msgDiv.innerText = data.message;
        }
    })
    .catch(error => {
        msgDiv.className = 'auth-msg error';
        msgDiv.innerText = 'Có lỗi xảy ra kết nối hệ thống. Vui lòng thử lại.';
        console.error('ForgotPassword error:', error);
    });

    return false;
}
