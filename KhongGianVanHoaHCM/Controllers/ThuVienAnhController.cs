using KhongGianVanHoaHCM.Data;
using KhongGianVanHoaHCM.Helpers;
using KhongGianVanHoaHCM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Controllers;

public class ThuVienAnhController : Controller
{
    private const int SoAnhMoiTrang = 12;
    private readonly KGVHDbContext _db;

    public ThuVienAnhController(KGVHDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? chuDe, int trang = 1)
    {
        var truyVan = _db.HinhAnhs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(chuDe))
            truyVan = truyVan.Where(h => h.ChuDe == chuDe);

        ViewBag.ChuDe = chuDe;
        ViewBag.DanhSachChuDe = await _db.HinhAnhs.AsNoTracking()
            .Where(h => h.ChuDe != null).Select(h => h.ChuDe!).Distinct().OrderBy(c => c).ToListAsync();

        var ds = await PaginatedList<HinhAnh>.TaoAsync(truyVan.OrderByDescending(h => h.NgayDang), trang, SoAnhMoiTrang);
        return View(ds);
    }
}
