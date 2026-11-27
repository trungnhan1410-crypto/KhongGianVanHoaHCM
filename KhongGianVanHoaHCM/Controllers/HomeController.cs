using System.Diagnostics;
using KhongGianVanHoaHCM.Data;
using KhongGianVanHoaHCM.Helpers;
using KhongGianVanHoaHCM.Models;
using KhongGianVanHoaHCM.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Controllers;

public class HomeController : Controller
{
    private readonly KGVHDbContext _db;

    public HomeController(KGVHDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var baiHienThi = _db.BaiViets.AsNoTracking().Include(b => b.ChuyenMuc).Where(b => b.HienThi);
        var bayGio = DateTime.Now;

        var vm = new TrangChuViewModel
        {
            BaiNoiBat = await baiHienThi.Where(b => b.NoiBat).OrderByDescending(b => b.NgayDang).Take(4).ToListAsync(),
            BaiMoi = await baiHienThi.OrderByDescending(b => b.NgayDang).Take(6).ToListAsync(),
            SuKienTieuBieu = await _db.SuKiens.AsNoTracking().OrderBy(s => s.Nam).ThenBy(s => s.ThuTu).Take(8).ToListAsync(),
            TuLieuMoi = await _db.TuLieus.AsNoTracking().OrderByDescending(t => t.NgayTao).Take(6).ToListAsync(),
            VideoMoi = await _db.Videos.AsNoTracking().OrderByDescending(v => v.NgayDang).Take(3).ToListAsync(),
            CuocThiDangMo = await _db.CuocThis.AsNoTracking()
                .Where(c => c.DangMo && c.NgayBatDau <= bayGio && c.NgayKetThuc >= bayGio)
                .OrderBy(c => c.NgayKetThuc).Take(2).ToListAsync(),
            CamTuongMoi = await _db.SoCamTuongs.AsNoTracking().Include(s => s.User)
                .Where(s => s.HienThi).OrderByDescending(s => s.NgayViet).Take(3).ToListAsync(),
            TongBaiViet = await _db.BaiViets.CountAsync(b => b.HienThi),
            TongTuLieu = await _db.TuLieus.CountAsync(),
            TongThanhVien = await _db.Users.CountAsync(),
            TongLuotThi = await _db.LuotThis.CountAsync(l => l.DaNop)
        };
        return View(vm);
    }

    public IActionResult GioiThieu() => View();

    public IActionResult LoiTrang(int ma)
    {
        ViewBag.MaLoi = ma;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
