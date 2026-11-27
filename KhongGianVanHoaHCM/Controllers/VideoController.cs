using KhongGianVanHoaHCM.Data;
using KhongGianVanHoaHCM.Helpers;
using KhongGianVanHoaHCM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Controllers;

public class VideoController : Controller
{
    private const int SoVideoMoiTrang = 9;
    private readonly KGVHDbContext _db;

    public VideoController(KGVHDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(int trang = 1)
    {
        var ds = await PaginatedList<Video>.TaoAsync(
            _db.Videos.AsNoTracking().OrderByDescending(v => v.NgayDang), trang, SoVideoMoiTrang);
        return View(ds);
    }

    public async Task<IActionResult> Xem(int id)
    {
        var video = await _db.Videos.FirstOrDefaultAsync(v => v.MaVideo == id);
        if (video == null) return NotFound();

        video.LuotXem++;
        await _db.SaveChangesAsync();

        ViewBag.VideoKhac = await _db.Videos.AsNoTracking()
            .Where(v => v.MaVideo != id).OrderByDescending(v => v.NgayDang).Take(6).ToListAsync();
        return View(video);
    }
}
