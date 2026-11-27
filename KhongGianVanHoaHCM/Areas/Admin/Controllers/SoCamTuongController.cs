using KhongGianVanHoaHCM.Data;
using KhongGianVanHoaHCM.Helpers;
using KhongGianVanHoaHCM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Areas.Admin.Controllers;

public class SoCamTuongController : AdminBaseController
{
    private const int SoDongMoiTrang = 15;
    private readonly KGVHDbContext _db;

    public SoCamTuongController(KGVHDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(bool? hienThi, int trang = 1)
    {
        var truyVan = _db.SoCamTuongs.AsNoTracking().Include(s => s.User).AsQueryable();
        if (hienThi.HasValue) truyVan = truyVan.Where(s => s.HienThi == hienThi.Value);

        ViewBag.HienThi = hienThi;
        var ds = await PaginatedList<SoCamTuong>.TaoAsync(truyVan.OrderByDescending(s => s.NgayViet), trang, SoDongMoiTrang);
        return View(ds);
    }

    [HttpPost]
    public async Task<IActionResult> AnHien(int id, bool? hienThi)
    {
        var ct = await _db.SoCamTuongs.FindAsync(id);
        if (ct == null) return NotFound();
        ct.HienThi = !ct.HienThi;
        await _db.SaveChangesAsync();
        ThongBaoThanhCong(ct.HienThi ? "Đã duyệt hiển thị cảm tưởng." : "Đã ẩn cảm tưởng.");
        return RedirectToAction(nameof(Index), new { hienThi });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, bool? hienThi)
    {
        var ct = await _db.SoCamTuongs.FindAsync(id);
        if (ct == null) return NotFound();
        _db.SoCamTuongs.Remove(ct);
        await _db.SaveChangesAsync();
        ThongBaoThanhCong("Đã xóa cảm tưởng.");
        return RedirectToAction(nameof(Index), new { hienThi });
    }
}
