// Tự ẩn thông báo sau 6 giây
document.addEventListener("DOMContentLoaded", function () {
    document.querySelectorAll(".alert-tu-an").forEach(function (el) {
        setTimeout(function () {
            if (window.bootstrap) bootstrap.Alert.getOrCreateInstance(el).close();
        }, 6000);
    });

    // Xác nhận trước khi gửi các form có thuộc tính data-xac-nhan
    document.querySelectorAll("form[data-xac-nhan]").forEach(function (form) {
        form.addEventListener("submit", function (e) {
            if (!confirm(form.getAttribute("data-xac-nhan"))) e.preventDefault();
        });
    });

    // Bật/tắt sidebar trang quản trị trên màn hình nhỏ
    var nut = document.getElementById("nutSidebar");
    if (nut) nut.addEventListener("click", function () {
        document.querySelector(".ad-sidebar").classList.toggle("mo");
    });
});
