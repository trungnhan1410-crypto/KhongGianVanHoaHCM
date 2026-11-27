using KhongGianVanHoaHCM.Data;
using KhongGianVanHoaHCM.Helpers;
using KhongGianVanHoaHCM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Areas.Admin.Controllers;

public class BinhLuanController : AdminBaseController
{
    private const int SoDongMoiTrang = 15;
    private readonly KGVHDbContext _db;

    public BinhLuanController(KGVHDbContext db)
    {
        _db = db;
    }

    /// <param name="trangThai">cho-duyet | da-duyet | (rỗng = tất cả)</param>
    public async Task<IActionResult> Index(string? trangThai = "cho-duyet", int trang = 1)
    {
        var truyVan = _db.BinhLuans.AsNoTracking().Include(b => b.User).Include(b => b.BaiViet).AsQueryable();
        if (trangThai == "cho-duyet") truyVan = truyVan.Where(b => !b.DaDuyet);
        else if (trangThai == "da-duyet") truyVan = truyVan.Where(b => b.DaDuyet);

        ViewBag.TrangThai = trangThai;
        var ds = await PaginatedList<BinhLuan>.TaoAsync(truyVan.OrderByDescending(b => b.NgayGui), trang, SoDongMoiTrang);
        return View(ds);
    }

    [HttpPost]
    public async Task<IActionResult> Duyet(int id, string? trangThai)
    {
        var bl = await _db.BinhLuans.FindAsync(id);
        if (bl == null) return NotFound();
        bl.DaDuyet = !bl.DaDuyet;
        await _db.SaveChangesAsync();
        ThongBaoThanhCong(bl.DaDuyet ? "Đã duyệt bình luận." : "Đã ẩn bình luận.");
        return RedirectToAction(nameof(Index), new { trangThai });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, string? trangThai)
    {
        var bl = await _db.BinhLuans.FindAsync(id);
        if (bl == null) return NotFound();
        _db.BinhLuans.Remove(bl);
        await _db.SaveChangesAsync();
        ThongBaoThanhCong("Đã xóa bình luận.");
        return RedirectToAction(nameof(Index), new { trangThai });
    }
}
