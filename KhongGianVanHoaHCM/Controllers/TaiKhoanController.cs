using KhongGianVanHoaHCM.Data;
using KhongGianVanHoaHCM.Helpers;
using KhongGianVanHoaHCM.Models;
using KhongGianVanHoaHCM.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Controllers;

/// <summary>Đăng ký, đăng nhập, đăng xuất, hồ sơ cá nhân và đổi mật khẩu (ASP.NET Core Identity).</summary>
public class TaiKhoanController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly KGVHDbContext _db;

    public TaiKhoanController(UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager, KGVHDbContext db)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _db = db;
    }

    [HttpGet]
    public IActionResult DangNhap(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        return View(new DangNhapViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    public async Task<IActionResult> DangNhap(DangNhapViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng.");
            return View(model);
        }

        var ketQua = await _signInManager.PasswordSignInAsync(user, model.MatKhau, model.GhiNho, lockoutOnFailure: true);
        if (ketQua.Succeeded)
        {
            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return LocalRedirect(model.ReturnUrl);

            if (await _userManager.IsInRoleAsync(user, VaiTro.Admin))
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, ketQua.IsLockedOut
            ? "Tài khoản đang bị khóa. Vui lòng thử lại sau hoặc liên hệ quản trị viên."
            : "Email hoặc mật khẩu không đúng.");
        return View(model);
    }

    [HttpGet]
    public IActionResult DangKy()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        return View(new DangKyViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> DangKy(DangKyViewModel model)
    {
        if (!HangSo.LoaiThanhVien.Contains(model.LoaiThanhVien))
            ModelState.AddModelError(nameof(model.LoaiThanhVien), "Đối tượng không hợp lệ.");
        if (!ModelState.IsValid) return View(model);

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            HoTen = model.HoTen.Trim(),
            PhoneNumber = model.SoDienThoai,
            DonVi = model.DonVi,
            LoaiThanhVien = model.LoaiThanhVien,
            NgayTao = DateTime.Now
        };

        var ketQua = await _userManager.CreateAsync(user, model.MatKhau);
        if (!ketQua.Succeeded)
        {
            // Bỏ các thông báo trùng (VD: DuplicateUserName và DuplicateEmail cùng dịch thành một câu)
            foreach (var loi in ketQua.Errors.Select(DichLoiIdentity).Distinct())
                ModelState.AddModelError(string.Empty, loi);
            return View(model);
        }

        await _userManager.AddToRoleAsync(user, VaiTro.ThanhVien);
        await _signInManager.SignInAsync(user, isPersistent: false);

        TempData["ThanhCong"] = $"Chào mừng {user.HoTen} đến với Không gian văn hóa Hồ Chí Minh trực tuyến!";
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> DangXuat()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult TuChoiTruyCap() => View();

    [Authorize]
    public async Task<IActionResult> HoSo()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();
        return View(await TaoHoSoAsync(user));
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> HoSo(HoSoViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        if (model.LoaiThanhVien != null && !HangSo.LoaiThanhVien.Contains(model.LoaiThanhVien))
            ModelState.AddModelError(nameof(model.LoaiThanhVien), "Đối tượng không hợp lệ.");

        if (!ModelState.IsValid)
        {
            var hoSo = await TaoHoSoAsync(user);
            hoSo.HoTen = model.HoTen;
            hoSo.SoDienThoai = model.SoDienThoai;
            hoSo.DonVi = model.DonVi;
            hoSo.LoaiThanhVien = model.LoaiThanhVien;
            return View(hoSo);
        }

        user.HoTen = model.HoTen.Trim();
        user.PhoneNumber = model.SoDienThoai;
        user.DonVi = model.DonVi;
        user.LoaiThanhVien = model.LoaiThanhVien;
        await _userManager.UpdateAsync(user);
        await _signInManager.RefreshSignInAsync(user);

        TempData["ThanhCong"] = "Đã cập nhật hồ sơ.";
        return RedirectToAction(nameof(HoSo));
    }

    [Authorize]
    public IActionResult DoiMatKhau() => View(new DoiMatKhauViewModel());

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> DoiMatKhau(DoiMatKhauViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var ketQua = await _userManager.ChangePasswordAsync(user, model.MatKhauCu, model.MatKhauMoi);
        if (!ketQua.Succeeded)
        {
            // Bỏ các thông báo trùng (VD: DuplicateUserName và DuplicateEmail cùng dịch thành một câu)
            foreach (var loi in ketQua.Errors.Select(DichLoiIdentity).Distinct())
                ModelState.AddModelError(string.Empty, loi);
            return View(model);
        }

        await _signInManager.RefreshSignInAsync(user);
        TempData["ThanhCong"] = "Đổi mật khẩu thành công.";
        return RedirectToAction(nameof(HoSo));
    }

    private async Task<HoSoViewModel> TaoHoSoAsync(ApplicationUser user)
    {
        var luotThi = _db.LuotThis.Where(l => l.UserId == user.Id && l.DaNop);
        return new HoSoViewModel
        {
            Email = user.Email ?? string.Empty,
            HoTen = user.HoTen,
            SoDienThoai = user.PhoneNumber,
            DonVi = user.DonVi,
            LoaiThanhVien = user.LoaiThanhVien,
            NgayTao = user.NgayTao,
            SoLuotThi = await luotThi.CountAsync(),
            DiemCaoNhat = await luotThi.AnyAsync() ? await luotThi.MaxAsync(l => l.Diem) : null,
            SoDangKyLamTheo = await _db.DangKyLamTheos.CountAsync(d => d.UserId == user.Id)
        };
    }

    /// <summary>Việt hóa một số thông báo lỗi thường gặp của Identity.</summary>
    private static string DichLoiIdentity(IdentityError loi) => loi.Code switch
    {
        "DuplicateUserName" or "DuplicateEmail" => "Email này đã được sử dụng.",
        "PasswordTooShort" => "Mật khẩu quá ngắn (tối thiểu 6 ký tự).",
        "PasswordRequiresDigit" => "Mật khẩu phải có ít nhất một chữ số.",
        "PasswordRequiresLower" => "Mật khẩu phải có ít nhất một chữ thường.",
        "PasswordMismatch" => "Mật khẩu hiện tại không đúng.",
        "InvalidEmail" => "Email không hợp lệ.",
        _ => loi.Description
    };
}
