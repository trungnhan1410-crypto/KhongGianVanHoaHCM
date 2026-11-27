using KhongGianVanHoaHCM.Helpers;
using KhongGianVanHoaHCM.Models;
using KhongGianVanHoaHCM.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Areas.Admin.Controllers;

/// <summary>Quản lý tài khoản: xem danh sách, khóa/mở khóa, phân quyền.</summary>
public class NguoiDungController : AdminBaseController
{
    private readonly UserManager<ApplicationUser> _userManager;

    public NguoiDungController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(string? tuKhoa)
    {
        var truyVan = _userManager.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var k = tuKhoa.Trim();
            truyVan = truyVan.Where(u => u.HoTen.Contains(k) || (u.Email != null && u.Email.Contains(k)));
        }

        var users = await truyVan.OrderByDescending(u => u.NgayTao).ToListAsync();
        var ds = new List<NguoiDungViewModel>();
        foreach (var u in users)
        {
            var vaiTros = await _userManager.GetRolesAsync(u);
            ds.Add(new NguoiDungViewModel
            {
                Id = u.Id,
                HoTen = u.HoTen,
                Email = u.Email ?? string.Empty,
                DonVi = u.DonVi,
                LoaiThanhVien = u.LoaiThanhVien,
                VaiTro = vaiTros.FirstOrDefault() ?? VaiTro.ThanhVien,
                BiKhoa = u.LockoutEnd.HasValue && u.LockoutEnd.Value > DateTimeOffset.UtcNow,
                NgayTao = u.NgayTao
            });
        }

        ViewBag.TuKhoa = tuKhoa;
        return View(ds);
    }

    [HttpPost]
    public async Task<IActionResult> KhoaMo(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();
        if (user.Id == _userManager.GetUserId(User))
        {
            ThongBaoLoi("Bạn không thể tự khóa tài khoản của mình.");
            return RedirectToAction(nameof(Index));
        }

        var dangKhoa = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow;
        await _userManager.SetLockoutEnabledAsync(user, true);
        await _userManager.SetLockoutEndDateAsync(user, dangKhoa ? null : DateTimeOffset.UtcNow.AddYears(100));
        // Đổi SecurityStamp để vô hiệu hóa cookie đăng nhập hiện tại của tài khoản bị khóa
        if (!dangKhoa) await _userManager.UpdateSecurityStampAsync(user);

        ThongBaoThanhCong(dangKhoa ? $"Đã mở khóa tài khoản {user.Email}." : $"Đã khóa tài khoản {user.Email}.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> PhanQuyen(string id, string vaiTro)
    {
        if (!VaiTro.TatCa.Contains(vaiTro)) return BadRequest();
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();
        if (user.Id == _userManager.GetUserId(User))
        {
            ThongBaoLoi("Bạn không thể tự thay đổi vai trò của mình.");
            return RedirectToAction(nameof(Index));
        }

        var vaiTroHienTai = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, vaiTroHienTai);
        await _userManager.AddToRoleAsync(user, vaiTro);
        await _userManager.UpdateSecurityStampAsync(user);

        ThongBaoThanhCong($"Đã phân quyền {VaiTro.TenHienThi(vaiTro)} cho {user.Email}.");
        return RedirectToAction(nameof(Index));
    }
}
