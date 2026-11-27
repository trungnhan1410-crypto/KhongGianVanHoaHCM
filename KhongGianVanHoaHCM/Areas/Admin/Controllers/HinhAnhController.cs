using KhongGianVanHoaHCM.Data;
using KhongGianVanHoaHCM.Helpers;
using KhongGianVanHoaHCM.Models;
using KhongGianVanHoaHCM.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Areas.Admin.Controllers;

public class HinhAnhController : AdminBaseController
{
    private const int SoAnhMoiTrang = 12;
    private readonly KGVHDbContext _db;
    private readonly ITepTinService _tepTin;

    public HinhAnhController(KGVHDbContext db, ITepTinService tepTin)
    {
        _db = db;
        _tepTin = tepTin;
    }

    public async Task<IActionResult> Index(int trang = 1)
    {
        var ds = await PaginatedList<HinhAnh>.TaoAsync(
            _db.HinhAnhs.AsNoTracking().OrderByDescending(h => h.NgayDang), trang, SoAnhMoiTrang);
        return View(ds);
    }

    public IActionResult Create() => View(new HinhAnh());

    /// <summary>Tải lên nhiều ảnh cùng lúc; các ảnh dùng chung tiêu đề, chủ đề, chú thích.</summary>
    [HttpPost]
    [RequestSizeLimit(60L * 1024 * 1024)]
    public async Task<IActionResult> Create(HinhAnh model, List<IFormFile>? files)
    {
        ModelState.Remove(nameof(HinhAnh.DuongDan));
        if (files == null || files.Count == 0)
            ModelState.AddModelError(string.Empty, "Vui lòng chọn ít nhất một ảnh.");
        if (!ModelState.IsValid) return View(model);

        var soAnh = 0;
        foreach (var file in files!)
        {
            try
            {
                var duongDan = await _tepTin.LuuAnhAsync(file, "hinhanh");
                if (duongDan == null) continue;
                soAnh++;
                _db.HinhAnhs.Add(new HinhAnh
                {
                    TieuDe = files.Count > 1 ? $"{model.TieuDe} ({soAnh})" : model.TieuDe,
                    MoTa = model.MoTa,
                    ChuDe = model.ChuDe,
                    DuongDan = duongDan,
                    NgayDang = DateTime.Now
                });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, $"{file.FileName}: {ex.Message}");
            }
        }

        if (soAnh > 0)
        {
            await _db.SaveChangesAsync();
            ThongBaoThanhCong($"Đã tải lên {soAnh} ảnh.");
        }
        if (!ModelState.IsValid) return View(model);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var ha = await _db.HinhAnhs.FindAsync(id);
        return ha == null ? NotFound() : View(ha);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, HinhAnh model)
    {
        if (id != model.MaHinhAnh) return BadRequest();
        ModelState.Remove(nameof(HinhAnh.DuongDan));
        var ha = await _db.HinhAnhs.FindAsync(id);
        if (ha == null) return NotFound();
        if (!ModelState.IsValid)
        {
            model.DuongDan = ha.DuongDan;
            return View(model);
        }

        ha.TieuDe = model.TieuDe;
        ha.MoTa = model.MoTa;
        ha.ChuDe = model.ChuDe;
        await _db.SaveChangesAsync();
        ThongBaoThanhCong("Đã cập nhật thông tin ảnh.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var ha = await _db.HinhAnhs.FindAsync(id);
        if (ha == null) return NotFound();
        _tepTin.XoaAnh(ha.DuongDan);
        _db.HinhAnhs.Remove(ha);
        await _db.SaveChangesAsync();
        ThongBaoThanhCong("Đã xóa ảnh.");
        return RedirectToAction(nameof(Index));
    }
}
