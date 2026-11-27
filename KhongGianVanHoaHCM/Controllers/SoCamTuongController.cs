using System.Security.Claims;
using KhongGianVanHoaHCM.Data;
using KhongGianVanHoaHCM.Helpers;
using KhongGianVanHoaHCM.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Controllers;

/// <summary>Sổ cảm tưởng trực tuyến.</summary>
public class SoCamTuongController : Controller
{
    private const int SoMucMoiTrang = 10;
    private readonly KGVHDbContext _db;

    public SoCamTuongController(KGVHDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(int trang = 1)
    {
        var ds = await PaginatedList<SoCamTuong>.TaoAsync(
            _db.SoCamTuongs.AsNoTracking().Include(s => s.User)
                .Where(s => s.HienThi).OrderByDescending(s => s.NgayViet),
            trang, SoMucMoiTrang);
        return View(ds);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Viet(string? noiDung)
    {
        noiDung = noiDung?.Trim();
        if (string.IsNullOrEmpty(noiDung) || noiDung.Length < 10 || noiDung.Length > 2000)
        {
            TempData["Loi"] = "Cảm tưởng phải từ 10 đến 2000 ký tự.";
            return RedirectToAction(nameof(Index));
        }

        _db.SoCamTuongs.Add(new SoCamTuong
        {
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
            NoiDung = noiDung,
            NgayViet = DateTime.Now,
            HienThi = User.IsInRole(VaiTro.Admin)
        });
        await _db.SaveChangesAsync();

        TempData["ThanhCong"] = "Cảm ơn bạn đã ghi cảm tưởng! Nội dung sẽ hiển thị sau khi được duyệt.";
        return RedirectToAction(nameof(Index));
    }
}
