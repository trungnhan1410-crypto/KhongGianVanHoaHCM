using KhongGianVanHoaHCM.Data;
using KhongGianVanHoaHCM.Helpers;
using KhongGianVanHoaHCM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Areas.Admin.Controllers;

/// <summary>Duyệt, theo dõi và đánh giá bản đăng ký học tập và làm theo của thành viên.</summary>
public class DangKyLamTheoController : AdminBaseController
{
    private const int SoDongMoiTrang = 15;
    private readonly KGVHDbContext _db;

    public DangKyLamTheoController(KGVHDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(TrangThaiDangKy? trangThai, string? namHoc, string? tuKhoa, int trang = 1)
    {
        var truyVan = _db.DangKyLamTheos.AsNoTracking().Include(d => d.User).AsQueryable();
        if (trangThai.HasValue) truyVan = truyVan.Where(d => d.TrangThai == trangThai.Value);
        if (!string.IsNullOrWhiteSpace(namHoc)) truyVan = truyVan.Where(d => d.NamHoc == namHoc);
        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var k = tuKhoa.Trim();
            truyVan = truyVan.Where(d => d.User!.HoTen.Contains(k) || (d.User.DonVi != null && d.User.DonVi.Contains(k)));
        }

        ViewBag.TrangThai = trangThai;
        ViewBag.NamHoc = namHoc;
        ViewBag.TuKhoa = tuKhoa;
        ViewBag.DsNamHoc = await _db.DangKyLamTheos.Select(d => d.NamHoc).Distinct().OrderByDescending(n => n).ToListAsync();

        var ds = await PaginatedList<DangKyLamTheo>.TaoAsync(truyVan.OrderByDescending(d => d.NgayDangKy), trang, SoDongMoiTrang);
        return View(ds);
    }

    public async Task<IActionResult> ChiTiet(int id)
    {
        var dk = await _db.DangKyLamTheos.Include(d => d.User).FirstOrDefaultAsync(d => d.MaDangKy == id);
        return dk == null ? NotFound() : View(dk);
    }

    [HttpPost]
    public async Task<IActionResult> XuLy(int id, TrangThaiDangKy trangThai, string? xepLoai, string? nhanXet)
    {
        var dk = await _db.DangKyLamTheos.FindAsync(id);
        if (dk == null) return NotFound();

        if (xepLoai != null && !HangSo.XepLoaiLamTheo.Contains(xepLoai)) xepLoai = null;
        if (trangThai == TrangThaiDangKy.HoanThanh && xepLoai == null)
        {
            ThongBaoLoi("Vui lòng chọn xếp loại khi đánh giá hoàn thành.");
            return RedirectToAction(nameof(ChiTiet), new { id });
        }

        dk.TrangThai = trangThai;
        dk.XepLoai = trangThai == TrangThaiDangKy.HoanThanh ? xepLoai : null;
        dk.NhanXet = string.IsNullOrWhiteSpace(nhanXet) ? null : nhanXet.Trim();
        dk.NgayCapNhat = DateTime.Now;
        await _db.SaveChangesAsync();

        ThongBaoThanhCong($"Đã cập nhật trạng thái: {trangThai.TenHienThi()}.");
        return RedirectToAction(nameof(Index));
    }
}
