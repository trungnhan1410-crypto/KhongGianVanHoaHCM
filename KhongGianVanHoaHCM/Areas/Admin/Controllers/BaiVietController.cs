using KhongGianVanHoaHCM.Data;
using KhongGianVanHoaHCM.Helpers;
using KhongGianVanHoaHCM.Models;
using KhongGianVanHoaHCM.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Areas.Admin.Controllers;

public class BaiVietController : AdminBaseController
{
    private const int SoDongMoiTrang = 10;
    private readonly KGVHDbContext _db;
    private readonly ITepTinService _tepTin;

    public BaiVietController(KGVHDbContext db, ITepTinService tepTin)
    {
        _db = db;
        _tepTin = tepTin;
    }

    public async Task<IActionResult> Index(int? chuyenMuc, string? tuKhoa, int trang = 1)
    {
        var truyVan = _db.BaiViets.AsNoTracking().Include(b => b.ChuyenMuc).AsQueryable();
        if (chuyenMuc.HasValue) truyVan = truyVan.Where(b => b.MaChuyenMuc == chuyenMuc.Value);
        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var k = tuKhoa.Trim();
            truyVan = truyVan.Where(b => b.TieuDe.Contains(k));
        }

        ViewBag.ChuyenMuc = chuyenMuc;
        ViewBag.TuKhoa = tuKhoa;
        ViewBag.DsChuyenMuc = new SelectList(await _db.ChuyenMucs.OrderBy(c => c.ThuTu).ToListAsync(),
            nameof(ChuyenMuc.MaChuyenMuc), nameof(ChuyenMuc.TenChuyenMuc), chuyenMuc);

        var ds = await PaginatedList<BaiViet>.TaoAsync(truyVan.OrderByDescending(b => b.NgayDang), trang, SoDongMoiTrang);
        return View(ds);
    }

    public async Task<IActionResult> Create()
    {
        await NapDanhSachChuyenMucAsync(null);
        return View(new BaiViet { NgayDang = DateTime.Now, HienThi = true });
    }

    [HttpPost]
    public async Task<IActionResult> Create(BaiViet model, IFormFile? fileAnh)
    {
        if (!ModelState.IsValid)
        {
            await NapDanhSachChuyenMucAsync(model.MaChuyenMuc);
            return View(model);
        }

        try
        {
            model.AnhDaiDien = await _tepTin.LuuAnhAsync(fileAnh, "baiviet");
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("fileAnh", ex.Message);
            await NapDanhSachChuyenMucAsync(model.MaChuyenMuc);
            return View(model);
        }

        model.MaBaiViet = 0;
        model.LuotXem = 0;
        model.NguoiDang = User.Identity?.Name;
        _db.BaiViets.Add(model);
        await _db.SaveChangesAsync();

        ThongBaoThanhCong("Đã đăng bài viết mới.");
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var bv = await _db.BaiViets.FindAsync(id);
        if (bv == null) return NotFound();
        await NapDanhSachChuyenMucAsync(bv.MaChuyenMuc);
        return View(bv);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, BaiViet model, IFormFile? fileAnh, bool xoaAnh = false)
    {
        if (id != model.MaBaiViet) return BadRequest();
        var bv = await _db.BaiViets.FindAsync(id);
        if (bv == null) return NotFound();

        if (!ModelState.IsValid)
        {
            model.AnhDaiDien = bv.AnhDaiDien;
            await NapDanhSachChuyenMucAsync(model.MaChuyenMuc);
            return View(model);
        }

        try
        {
            var anhMoi = await _tepTin.LuuAnhAsync(fileAnh, "baiviet");
            if (anhMoi != null || xoaAnh)
            {
                _tepTin.XoaAnh(bv.AnhDaiDien);
                bv.AnhDaiDien = anhMoi;
            }
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("fileAnh", ex.Message);
            model.AnhDaiDien = bv.AnhDaiDien;
            await NapDanhSachChuyenMucAsync(model.MaChuyenMuc);
            return View(model);
        }

        // Chỉ cập nhật các trường được phép sửa (tránh over-posting)
        bv.TieuDe = model.TieuDe;
        bv.TomTat = model.TomTat;
        bv.NoiDung = model.NoiDung;
        bv.MaChuyenMuc = model.MaChuyenMuc;
        bv.NguonTrich = model.NguonTrich;
        bv.NgayDang = model.NgayDang;
        bv.NoiBat = model.NoiBat;
        bv.HienThi = model.HienThi;
        await _db.SaveChangesAsync();

        ThongBaoThanhCong("Đã cập nhật bài viết.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> AnHien(int id)
    {
        var bv = await _db.BaiViets.FindAsync(id);
        if (bv == null) return NotFound();
        bv.HienThi = !bv.HienThi;
        await _db.SaveChangesAsync();
        ThongBaoThanhCong(bv.HienThi ? "Bài viết đã được hiển thị." : "Bài viết đã được ẩn.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var bv = await _db.BaiViets.FindAsync(id);
        if (bv == null) return NotFound();

        _tepTin.XoaAnh(bv.AnhDaiDien);
        _db.BaiViets.Remove(bv); // Bình luận của bài viết bị xóa theo (Cascade)
        await _db.SaveChangesAsync();
        ThongBaoThanhCong("Đã xóa bài viết.");
        return RedirectToAction(nameof(Index));
    }

    private async Task NapDanhSachChuyenMucAsync(int? daChon)
    {
        ViewBag.DsChuyenMuc = new SelectList(await _db.ChuyenMucs.OrderBy(c => c.ThuTu).ToListAsync(),
            nameof(ChuyenMuc.MaChuyenMuc), nameof(ChuyenMuc.TenChuyenMuc), daChon);
    }
}
