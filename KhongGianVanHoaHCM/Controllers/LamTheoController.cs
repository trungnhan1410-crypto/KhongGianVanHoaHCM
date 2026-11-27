using System.Security.Claims;
using KhongGianVanHoaHCM.Data;
using KhongGianVanHoaHCM.Helpers;
using KhongGianVanHoaHCM.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Controllers;

/// <summary>Đăng ký "Học tập và làm theo tư tưởng, đạo đức, phong cách Hồ Chí Minh".</summary>
[Authorize]
public class LamTheoController : Controller
{
    private readonly KGVHDbContext _db;

    public LamTheoController(KGVHDbContext db)
    {
        _db = db;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var ds = await _db.DangKyLamTheos.AsNoTracking()
            .Where(d => d.UserId == UserId)
            .OrderByDescending(d => d.NgayDangKy)
            .ToListAsync();
        return View(ds);
    }

    public IActionResult DangKy()
    {
        return View(new DangKyLamTheo { NamHoc = HangSo.NamHocHienTai() });
    }

    [HttpPost]
    public async Task<IActionResult> DangKy([Bind("NamHoc,NoiDungDangKy")] DangKyLamTheo model)
    {
        ModelState.Remove(nameof(DangKyLamTheo.UserId));

        var daCo = await _db.DangKyLamTheos.AnyAsync(d => d.UserId == UserId && d.NamHoc == model.NamHoc
                                                          && d.TrangThai != TrangThaiDangKy.KhongDuyet);
        if (daCo)
            ModelState.AddModelError(nameof(DangKyLamTheo.NamHoc), "Bạn đã có bản đăng ký cho năm học này.");

        if (!ModelState.IsValid) return View(model);

        model.UserId = UserId;
        model.NgayDangKy = DateTime.Now;
        model.TrangThai = TrangThaiDangKy.ChoDuyet;
        _db.DangKyLamTheos.Add(model);
        await _db.SaveChangesAsync();

        TempData["ThanhCong"] = "Đã gửi bản đăng ký làm theo. Vui lòng chờ đơn vị duyệt.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Cập nhật kết quả thực hiện (chỉ khi bản đăng ký đã được duyệt).</summary>
    public async Task<IActionResult> CapNhat(int id)
    {
        var dk = await _db.DangKyLamTheos.FirstOrDefaultAsync(d => d.MaDangKy == id && d.UserId == UserId);
        if (dk == null) return NotFound();
        if (dk.TrangThai != TrangThaiDangKy.DaDuyet)
        {
            TempData["Loi"] = "Chỉ cập nhật kết quả cho bản đăng ký đã được duyệt.";
            return RedirectToAction(nameof(Index));
        }
        return View(dk);
    }

    [HttpPost]
    public async Task<IActionResult> CapNhat(int id, string? ketQuaThucHien)
    {
        var dk = await _db.DangKyLamTheos.FirstOrDefaultAsync(d => d.MaDangKy == id && d.UserId == UserId);
        if (dk == null) return NotFound();
        if (dk.TrangThai != TrangThaiDangKy.DaDuyet) return RedirectToAction(nameof(Index));

        ketQuaThucHien = ketQuaThucHien?.Trim();
        if (string.IsNullOrEmpty(ketQuaThucHien) || ketQuaThucHien.Length > 2000)
        {
            ModelState.AddModelError(nameof(DangKyLamTheo.KetQuaThucHien), "Vui lòng nhập kết quả (tối đa 2000 ký tự).");
            dk.KetQuaThucHien = ketQuaThucHien;
            return View(dk);
        }

        dk.KetQuaThucHien = ketQuaThucHien;
        dk.NgayCapNhat = DateTime.Now;
        await _db.SaveChangesAsync();

        TempData["ThanhCong"] = "Đã cập nhật kết quả thực hiện.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Huy(int id)
    {
        var dk = await _db.DangKyLamTheos.FirstOrDefaultAsync(d => d.MaDangKy == id && d.UserId == UserId);
        if (dk == null) return NotFound();
        if (dk.TrangThai != TrangThaiDangKy.ChoDuyet)
        {
            TempData["Loi"] = "Chỉ hủy được bản đăng ký đang chờ duyệt.";
        }
        else
        {
            _db.DangKyLamTheos.Remove(dk);
            await _db.SaveChangesAsync();
            TempData["ThanhCong"] = "Đã hủy bản đăng ký.";
        }
        return RedirectToAction(nameof(Index));
    }
}
