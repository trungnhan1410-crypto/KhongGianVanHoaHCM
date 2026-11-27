using KhongGianVanHoaHCM.Data;
using KhongGianVanHoaHCM.Helpers;
using KhongGianVanHoaHCM.Models;
using KhongGianVanHoaHCM.Services;
using KhongGianVanHoaHCM.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Controllers;

/// <summary>Tủ sách điện tử về Bác.</summary>
public class TuSachController : Controller
{
    private const int SoMucMoiTrang = 12;
    private readonly KGVHDbContext _db;
    private readonly ITepTinService _tepTin;

    public TuSachController(KGVHDbContext db, ITepTinService tepTin)
    {
        _db = db;
        _tepTin = tepTin;
    }

    public async Task<IActionResult> Index(string? tuKhoa, LoaiTuLieu? loai, bool chiBanDienTu = false, int trang = 1)
    {
        var truyVan = _db.TuLieus.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var k = tuKhoa.Trim();
            truyVan = truyVan.Where(t => t.TenTuLieu.Contains(k) || (t.TacGia != null && t.TacGia.Contains(k)));
        }
        if (loai.HasValue) truyVan = truyVan.Where(t => t.Loai == loai.Value);
        if (chiBanDienTu) truyVan = truyVan.Where(t => t.TepPdf != null);

        var vm = new TuSachIndexViewModel
        {
            TuKhoa = tuKhoa,
            Loai = loai,
            ChiBanDienTu = chiBanDienTu,
            TuLieus = await PaginatedList<TuLieu>.TaoAsync(
                truyVan.OrderBy(t => t.Loai).ThenByDescending(t => t.NgayTao), trang, SoMucMoiTrang)
        };
        return View(vm);
    }

    public async Task<IActionResult> ChiTiet(int id)
    {
        var tuLieu = await _db.TuLieus.AsNoTracking().FirstOrDefaultAsync(t => t.MaTuLieu == id);
        if (tuLieu == null) return NotFound();

        ViewBag.CungLoai = await _db.TuLieus.AsNoTracking()
            .Where(t => t.Loai == tuLieu.Loai && t.MaTuLieu != id)
            .OrderByDescending(t => t.NgayTao).Take(4).ToListAsync();
        return View(tuLieu);
    }

    /// <summary>Trang đọc tư liệu PDF trực tuyến – yêu cầu đăng nhập.</summary>
    [Authorize]
    public async Task<IActionResult> Doc(int id)
    {
        var tuLieu = await _db.TuLieus.FirstOrDefaultAsync(t => t.MaTuLieu == id);
        if (tuLieu == null || _tepTin.LayDuongDanPdf(tuLieu.TepPdf) == null)
        {
            TempData["Loi"] = "Tư liệu này chưa có bản điện tử.";
            return RedirectToAction(nameof(ChiTiet), new { id });
        }

        tuLieu.LuotXem++;
        await _db.SaveChangesAsync();
        return View(tuLieu);
    }

    /// <summary>Trả về nội dung tệp PDF (lưu ngoài wwwroot nên không truy cập trực tiếp được).</summary>
    [Authorize]
    public async Task<IActionResult> TepPdf(int id)
    {
        var tuLieu = await _db.TuLieus.AsNoTracking().FirstOrDefaultAsync(t => t.MaTuLieu == id);
        var duongDan = _tepTin.LayDuongDanPdf(tuLieu?.TepPdf);
        if (duongDan == null) return NotFound();

        // Không cho trình duyệt lưu bộ nhớ đệm: sau khi đăng xuất, mở lại liên kết phải được kiểm tra quyền lại
        Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
        Response.Headers.Pragma = "no-cache";
        return PhysicalFile(duongDan, "application/pdf", enableRangeProcessing: true);
    }
}
