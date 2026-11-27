using KhongGianVanHoaHCM.Data;
using KhongGianVanHoaHCM.Helpers;
using KhongGianVanHoaHCM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Areas.Admin.Controllers;

public class VideoController : AdminBaseController
{
    private readonly KGVHDbContext _db;

    public VideoController(KGVHDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var ds = await _db.Videos.AsNoTracking().OrderByDescending(v => v.NgayDang).ToListAsync();
        return View(ds);
    }

    public IActionResult Create() => View(new Video());

    [HttpPost]
    public async Task<IActionResult> Create(Video model)
    {
        KiemTraLienKet(model);
        if (!ModelState.IsValid) return View(model);

        model.MaVideo = 0;
        model.LuotXem = 0;
        model.NgayDang = DateTime.Now;
        _db.Videos.Add(model);
        await _db.SaveChangesAsync();
        ThongBaoThanhCong("Đã thêm video.");
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var v = await _db.Videos.FindAsync(id);
        return v == null ? NotFound() : View(v);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, Video model)
    {
        if (id != model.MaVideo) return BadRequest();
        KiemTraLienKet(model);
        if (!ModelState.IsValid) return View(model);

        var v = await _db.Videos.FindAsync(id);
        if (v == null) return NotFound();
        v.TieuDe = model.TieuDe;
        v.MoTa = model.MoTa;
        v.LienKetYoutube = model.LienKetYoutube;
        v.ThoiLuong = model.ThoiLuong;
        await _db.SaveChangesAsync();
        ThongBaoThanhCong("Đã cập nhật video.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var v = await _db.Videos.FindAsync(id);
        if (v == null) return NotFound();
        _db.Videos.Remove(v);
        await _db.SaveChangesAsync();
        ThongBaoThanhCong("Đã xóa video.");
        return RedirectToAction(nameof(Index));
    }

    private void KiemTraLienKet(Video model)
    {
        if (!string.IsNullOrWhiteSpace(model.LienKetYoutube) && YoutubeHelper.LayMaVideo(model.LienKetYoutube) == null)
            ModelState.AddModelError(nameof(Video.LienKetYoutube), "Liên kết YouTube không hợp lệ.");
    }
}
