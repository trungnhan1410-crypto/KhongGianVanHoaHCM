using System.Security.Claims;
using KhongGianVanHoaHCM.Data;
using KhongGianVanHoaHCM.Helpers;
using KhongGianVanHoaHCM.Models;
using KhongGianVanHoaHCM.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Controllers;

public class BaiVietController : Controller
{
    private const int SoBaiMoiTrang = 6;
    private readonly KGVHDbContext _db;

    public BaiVietController(KGVHDbContext db)
    {
        _db = db;
    }

    // GET: /BaiViet?chuyenMuc=1&tuKhoa=...&trang=1
    public async Task<IActionResult> Index(int? chuyenMuc, string? tuKhoa, int trang = 1)
    {
        var truyVan = _db.BaiViets.AsNoTracking().Include(b => b.ChuyenMuc).Where(b => b.HienThi);

        if (chuyenMuc.HasValue)
            truyVan = truyVan.Where(b => b.MaChuyenMuc == chuyenMuc.Value);

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var k = tuKhoa.Trim();
            truyVan = truyVan.Where(b => b.TieuDe.Contains(k) || (b.TomTat != null && b.TomTat.Contains(k)));
        }

        var vm = new BaiVietIndexViewModel
        {
            TuKhoa = tuKhoa,
            ChuyenMuc = chuyenMuc,
            ChuyenMucDangXem = chuyenMuc.HasValue ? await _db.ChuyenMucs.FindAsync(chuyenMuc.Value) : null,
            BaiViets = await PaginatedList<BaiViet>.TaoAsync(truyVan.OrderByDescending(b => b.NgayDang), trang, SoBaiMoiTrang),
            XemNhieu = await _db.BaiViets.AsNoTracking().Where(b => b.HienThi)
                .OrderByDescending(b => b.LuotXem).Take(5).ToListAsync()
        };
        return View(vm);
    }

    // GET: /BaiViet/ChiTiet/5
    public async Task<IActionResult> ChiTiet(int id)
    {
        var baiViet = await _db.BaiViets.Include(b => b.ChuyenMuc)
            .FirstOrDefaultAsync(b => b.MaBaiViet == id && b.HienThi);
        if (baiViet == null) return NotFound();

        baiViet.LuotXem++;
        await _db.SaveChangesAsync();

        var vm = new BaiVietChiTietViewModel
        {
            BaiViet = baiViet,
            BinhLuans = await _db.BinhLuans.AsNoTracking().Include(b => b.User)
                .Where(b => b.MaBaiViet == id && b.DaDuyet)
                .OrderByDescending(b => b.NgayGui).ToListAsync(),
            BaiLienQuan = await _db.BaiViets.AsNoTracking()
                .Where(b => b.HienThi && b.MaChuyenMuc == baiViet.MaChuyenMuc && b.MaBaiViet != id)
                .OrderByDescending(b => b.NgayDang).Take(4).ToListAsync()
        };
        return View(vm);
    }

    // POST: /BaiViet/GuiBinhLuan
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> GuiBinhLuan(int maBaiViet, string? noiDung)
    {
        if (!await _db.BaiViets.AnyAsync(b => b.MaBaiViet == maBaiViet && b.HienThi))
            return NotFound();

        noiDung = noiDung?.Trim();
        if (string.IsNullOrEmpty(noiDung) || noiDung.Length > 1000)
        {
            TempData["Loi"] = "Bình luận không được để trống và tối đa 1000 ký tự.";
            return RedirectToAction(nameof(ChiTiet), new { id = maBaiViet });
        }

        var laAdmin = User.IsInRole(VaiTro.Admin);
        _db.BinhLuans.Add(new BinhLuan
        {
            MaBaiViet = maBaiViet,
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
            NoiDung = noiDung,
            DaDuyet = laAdmin // Bình luận của quản trị viên được hiển thị ngay
        });
        await _db.SaveChangesAsync();

        TempData["ThanhCong"] = laAdmin
            ? "Đã đăng bình luận."
            : "Cảm ơn bạn! Bình luận sẽ hiển thị sau khi được quản trị viên duyệt.";
        return Redirect(Url.Action(nameof(ChiTiet), new { id = maBaiViet }) + "#binh-luan");
    }
}
