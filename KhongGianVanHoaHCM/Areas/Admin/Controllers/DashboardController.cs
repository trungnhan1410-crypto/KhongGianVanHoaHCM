using KhongGianVanHoaHCM.Data;
using KhongGianVanHoaHCM.Models;
using KhongGianVanHoaHCM.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Areas.Admin.Controllers;

public class DashboardController : AdminBaseController
{
    private readonly KGVHDbContext _db;

    public DashboardController(KGVHDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var thangDau = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-5);

        var thiTheoThang = await _db.LuotThis
            .Where(l => l.ThoiGianBatDau >= thangDau)
            .GroupBy(l => new { l.ThoiGianBatDau.Year, l.ThoiGianBatDau.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, SoLuot = g.Count() })
            .ToListAsync();

        var luotThiTheoThang = Enumerable.Range(0, 6)
            .Select(i => thangDau.AddMonths(i))
            .Select(t => new ThongKeItem
            {
                Nhan = $"{t.Month:00}/{t.Year}",
                GiaTri = thiTheoThang.FirstOrDefault(x => x.Year == t.Year && x.Month == t.Month)?.SoLuot ?? 0
            })
            .ToList();

        var luotDaNop = _db.LuotThis.Where(l => l.DaNop);

        var vm = new DashboardViewModel
        {
            TongBaiViet = await _db.BaiViets.CountAsync(),
            TongLuotXemBaiViet = await _db.BaiViets.SumAsync(b => b.LuotXem),
            TongTuLieu = await _db.TuLieus.CountAsync(),
            TongHinhAnh = await _db.HinhAnhs.CountAsync(),
            TongVideo = await _db.Videos.CountAsync(),
            TongThanhVien = await _db.Users.CountAsync(),
            TongLuotThi = await luotDaNop.CountAsync(),
            DiemTrungBinh = await luotDaNop.AnyAsync() ? await luotDaNop.AverageAsync(l => l.Diem) : 0,
            BinhLuanChoDuyet = await _db.BinhLuans.CountAsync(b => !b.DaDuyet),
            DangKyChoDuyet = await _db.DangKyLamTheos.CountAsync(d => d.TrangThai == TrangThaiDangKy.ChoDuyet),
            CamTuongChoDuyet = await _db.SoCamTuongs.CountAsync(s => !s.HienThi),
            LuotThiTheoThang = luotThiTheoThang,
            BaiVietTheoChuyenMuc = await _db.ChuyenMucs
                .OrderBy(c => c.ThuTu)
                .Select(c => new ThongKeItem { Nhan = c.TenChuyenMuc, GiaTri = c.BaiViets.Count })
                .ToListAsync(),
            BaiXemNhieu = await _db.BaiViets.AsNoTracking().Include(b => b.ChuyenMuc)
                .OrderByDescending(b => b.LuotXem).Take(5).ToListAsync(),
            LuotThiMoi = await _db.LuotThis.AsNoTracking().Include(l => l.User).Include(l => l.CuocThi)
                .Where(l => l.DaNop).OrderByDescending(l => l.ThoiGianNop).Take(5).ToListAsync()
        };
        return View(vm);
    }
}
