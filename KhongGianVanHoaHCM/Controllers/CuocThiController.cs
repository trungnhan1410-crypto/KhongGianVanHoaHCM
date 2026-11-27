using System.Security.Claims;
using KhongGianVanHoaHCM.Data;
using KhongGianVanHoaHCM.Services;
using KhongGianVanHoaHCM.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Controllers;

/// <summary>Cuộc thi trắc nghiệm trực tuyến tìm hiểu về Bác.</summary>
public class CuocThiController : Controller
{
    private readonly KGVHDbContext _db;
    private readonly ICuocThiService _cuocThiService;

    public CuocThiController(KGVHDbContext db, ICuocThiService cuocThiService)
    {
        _db = db;
        _cuocThiService = cuocThiService;
    }

    private string? UserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    public async Task<IActionResult> Index()
    {
        var ds = await _db.CuocThis.AsNoTracking()
            .Where(c => c.DangMo)
            .OrderByDescending(c => c.NgayBatDau)
            .ToListAsync();
        ViewBag.SoCauHoi = await _db.CauHois.GroupBy(c => c.MaCuocThi)
            .Select(g => new { g.Key, SoCau = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.SoCau);
        return View(ds);
    }

    public async Task<IActionResult> ChiTiet(int id)
    {
        var cuocThi = await _db.CuocThis.AsNoTracking().FirstOrDefaultAsync(c => c.MaCuocThi == id);
        if (cuocThi == null) return NotFound();

        var vm = new CuocThiChiTietViewModel
        {
            CuocThi = cuocThi,
            SoCauTrongNganHang = await _db.CauHois.CountAsync(c => c.MaCuocThi == id),
            BangXepHang = await LayBangXepHangAsync(id, 10)
        };
        if (UserId != null)
        {
            vm.LuotThiCuaToi = await _db.LuotThis.AsNoTracking()
                .Where(l => l.MaCuocThi == id && l.UserId == UserId)
                .OrderByDescending(l => l.ThoiGianBatDau).ToListAsync();
        }
        return View(vm);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> BatDau(int id)
    {
        var ketQua = await _cuocThiService.BatDauLuotThiAsync(id, UserId!);
        if (!ketQua.ThanhCong || ketQua.Ma == null)
        {
            TempData["Loi"] = ketQua.ThongBao;
            return RedirectToAction(nameof(ChiTiet), new { id });
        }
        return RedirectToAction(nameof(LamBai), new { id = ketQua.Ma });
    }

    [Authorize]
    public async Task<IActionResult> LamBai(int id)
    {
        var luotThi = await _db.LuotThis
            .Include(l => l.CuocThi)
            .Include(l => l.ChiTietLuotThis).ThenInclude(ct => ct.CauHoi)
            .FirstOrDefaultAsync(l => l.MaLuotThi == id && l.UserId == UserId);
        if (luotThi == null) return NotFound();
        if (luotThi.DaNop) return RedirectToAction(nameof(KetQua), new { id });

        var conLai = (int)(_cuocThiService.ThoiDiemHetGio(luotThi) - DateTime.Now).TotalSeconds;
        if (conLai <= 0)
        {
            // Hết giờ: chấm điểm với các câu đã lưu
            await _cuocThiService.NopBaiAsync(id, UserId!, new Dictionary<int, string?>());
            TempData["Loi"] = "Đã hết thời gian làm bài.";
            return RedirectToAction(nameof(KetQua), new { id });
        }

        var vm = new LamBaiViewModel
        {
            LuotThi = luotThi,
            CauHois = luotThi.ChiTietLuotThis.OrderBy(ct => ct.ThuTu).ToList(),
            SoGiayConLai = conLai
        };
        return View(vm);
    }

    /// <summary>Nộp bài: các đáp án được gửi lên dạng traLoi[maCauHoi] = A|B|C|D.</summary>
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> NopBai(int id, Dictionary<int, string?> traLoi)
    {
        var ketQua = await _cuocThiService.NopBaiAsync(id, UserId!, traLoi ?? new Dictionary<int, string?>());
        TempData[ketQua.ThanhCong ? "ThanhCong" : "Loi"] = ketQua.ThongBao;
        return ketQua.ThanhCong
            ? RedirectToAction(nameof(KetQua), new { id })
            : RedirectToAction(nameof(Index));
    }

    [Authorize]
    public async Task<IActionResult> KetQua(int id)
    {
        var luotThi = await _db.LuotThis.AsNoTracking()
            .Include(l => l.CuocThi)
            .Include(l => l.User)
            .Include(l => l.ChiTietLuotThis).ThenInclude(ct => ct.CauHoi)
            .FirstOrDefaultAsync(l => l.MaLuotThi == id);
        if (luotThi == null) return NotFound();

        // Thành viên chỉ xem được bài của mình; quản trị viên xem được tất cả
        if (luotThi.UserId != UserId && !User.IsInRole(Helpers.VaiTro.Admin)) return Forbid();
        if (!luotThi.DaNop) return RedirectToAction(nameof(LamBai), new { id });

        return View(luotThi);
    }

    [Authorize]
    public async Task<IActionResult> LichSu()
    {
        var ds = await _db.LuotThis.AsNoTracking()
            .Include(l => l.CuocThi)
            .Where(l => l.UserId == UserId)
            .OrderByDescending(l => l.ThoiGianBatDau)
            .ToListAsync();
        return View(ds);
    }

    /// <summary>Xếp hạng theo điểm cao nhất, nếu bằng điểm thì ai làm nhanh hơn xếp trên.</summary>
    private async Task<List<XepHangItem>> LayBangXepHangAsync(int maCuocThi, int soLuong)
    {
        var luotDaNop = await _db.LuotThis.AsNoTracking()
            .Include(l => l.User)
            .Where(l => l.MaCuocThi == maCuocThi && l.DaNop && l.ThoiGianNop != null)
            .ToListAsync();

        return luotDaNop
            .GroupBy(l => l.UserId)
            .Select(g =>
            {
                var tot = g.OrderByDescending(l => l.Diem).ThenBy(l => (l.ThoiGianNop!.Value - l.ThoiGianBatDau).TotalSeconds).First();
                return new XepHangItem
                {
                    HoTen = tot.User?.HoTen ?? "(ẩn danh)",
                    DonVi = tot.User?.DonVi,
                    DiemCaoNhat = tot.Diem,
                    ThoiGianNhanhNhat = (tot.ThoiGianNop!.Value - tot.ThoiGianBatDau).TotalSeconds,
                    SoLuot = g.Count()
                };
            })
            .OrderByDescending(x => x.DiemCaoNhat)
            .ThenBy(x => x.ThoiGianNhanhNhat)
            .Take(soLuong)
            .ToList();
    }
}
