using KhongGianVanHoaHCM.Data;
using KhongGianVanHoaHCM.Helpers;
using KhongGianVanHoaHCM.Models;
using KhongGianVanHoaHCM.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Areas.Admin.Controllers;

public class TuLieuController : AdminBaseController
{
    private const int SoDongMoiTrang = 10;
    private const long GioiHanRequest = 60L * 1024 * 1024;
    private readonly KGVHDbContext _db;
    private readonly ITepTinService _tepTin;

    public TuLieuController(KGVHDbContext db, ITepTinService tepTin)
    {
        _db = db;
        _tepTin = tepTin;
    }

    public async Task<IActionResult> Index(string? tuKhoa, LoaiTuLieu? loai, int trang = 1)
    {
        var truyVan = _db.TuLieus.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var k = tuKhoa.Trim();
            truyVan = truyVan.Where(t => t.TenTuLieu.Contains(k) || (t.TacGia != null && t.TacGia.Contains(k)));
        }
        if (loai.HasValue) truyVan = truyVan.Where(t => t.Loai == loai.Value);

        ViewBag.TuKhoa = tuKhoa;
        ViewBag.Loai = loai;
        var ds = await PaginatedList<TuLieu>.TaoAsync(truyVan.OrderByDescending(t => t.NgayTao), trang, SoDongMoiTrang);
        return View(ds);
    }

    public IActionResult Create() => View(new TuLieu());

    [HttpPost]
    [RequestSizeLimit(GioiHanRequest)]
    public async Task<IActionResult> Create(TuLieu model, IFormFile? fileAnh, IFormFile? filePdf)
    {
        if (!ModelState.IsValid) return View(model);

        try
        {
            model.AnhBia = await _tepTin.LuuAnhAsync(fileAnh, "tulieu");
            model.TepPdf = await _tepTin.LuuPdfAsync(filePdf);
        }
        catch (InvalidOperationException ex)
        {
            _tepTin.XoaAnh(model.AnhBia);
            model.AnhBia = null;
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }

        model.MaTuLieu = 0;
        model.LuotXem = 0;
        model.NgayTao = DateTime.Now;
        _db.TuLieus.Add(model);
        await _db.SaveChangesAsync();

        ThongBaoThanhCong("Đã thêm tư liệu vào tủ sách.");
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var tl = await _db.TuLieus.FindAsync(id);
        return tl == null ? NotFound() : View(tl);
    }

    [HttpPost]
    [RequestSizeLimit(GioiHanRequest)]
    public async Task<IActionResult> Edit(int id, TuLieu model, IFormFile? fileAnh, IFormFile? filePdf,
        bool xoaAnh = false, bool xoaPdf = false)
    {
        if (id != model.MaTuLieu) return BadRequest();
        var tl = await _db.TuLieus.FindAsync(id);
        if (tl == null) return NotFound();

        if (!ModelState.IsValid)
        {
            model.AnhBia = tl.AnhBia;
            model.TepPdf = tl.TepPdf;
            return View(model);
        }

        try
        {
            var anhMoi = await _tepTin.LuuAnhAsync(fileAnh, "tulieu");
            if (anhMoi != null || xoaAnh)
            {
                _tepTin.XoaAnh(tl.AnhBia);
                tl.AnhBia = anhMoi;
            }

            var pdfMoi = await _tepTin.LuuPdfAsync(filePdf);
            if (pdfMoi != null || xoaPdf)
            {
                _tepTin.XoaPdf(tl.TepPdf);
                tl.TepPdf = pdfMoi;
            }
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            model.AnhBia = tl.AnhBia;
            model.TepPdf = tl.TepPdf;
            return View(model);
        }

        tl.TenTuLieu = model.TenTuLieu;
        tl.TacGia = model.TacGia;
        tl.NhaXuatBan = model.NhaXuatBan;
        tl.NamXuatBan = model.NamXuatBan;
        tl.Loai = model.Loai;
        tl.MoTa = model.MoTa;
        tl.NgayTao = DateTime.Now;
        await _db.SaveChangesAsync();

        ThongBaoThanhCong("Đã cập nhật tư liệu.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var tl = await _db.TuLieus.FindAsync(id);
        if (tl == null) return NotFound();

        _tepTin.XoaAnh(tl.AnhBia);
        _tepTin.XoaPdf(tl.TepPdf);
        _db.TuLieus.Remove(tl);
        await _db.SaveChangesAsync();
        ThongBaoThanhCong("Đã xóa tư liệu.");
        return RedirectToAction(nameof(Index));
    }
}
