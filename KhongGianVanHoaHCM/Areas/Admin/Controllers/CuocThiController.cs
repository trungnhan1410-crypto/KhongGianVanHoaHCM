using KhongGianVanHoaHCM.Data;
using KhongGianVanHoaHCM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Areas.Admin.Controllers;

/// <summary>Quản lý cuộc thi, ngân hàng câu hỏi và kết quả thi.</summary>
public class CuocThiController : AdminBaseController
{
    private readonly KGVHDbContext _db;

    public CuocThiController(KGVHDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var ds = await _db.CuocThis.AsNoTracking()
            .OrderByDescending(c => c.NgayBatDau)
            .Select(c => new { CuocThi = c, SoCau = c.CauHois.Count, SoLuot = c.LuotThis.Count(l => l.DaNop) })
            .ToListAsync();
        ViewBag.SoCau = ds.ToDictionary(x => x.CuocThi.MaCuocThi, x => x.SoCau);
        ViewBag.SoLuot = ds.ToDictionary(x => x.CuocThi.MaCuocThi, x => x.SoLuot);
        return View(ds.Select(x => x.CuocThi).ToList());
    }

    public IActionResult Create() => View(new CuocThi());

    [HttpPost]
    public async Task<IActionResult> Create(CuocThi model)
    {
        KiemTraThoiGian(model);
        if (!ModelState.IsValid) return View(model);

        model.MaCuocThi = 0;
        _db.CuocThis.Add(model);
        await _db.SaveChangesAsync();
        ThongBaoThanhCong("Đã tạo cuộc thi. Hãy thêm câu hỏi cho cuộc thi.");
        return RedirectToAction(nameof(DanhSachCauHoi), new { id = model.MaCuocThi });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var ct = await _db.CuocThis.FindAsync(id);
        return ct == null ? NotFound() : View(ct);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, CuocThi model)
    {
        if (id != model.MaCuocThi) return BadRequest();
        KiemTraThoiGian(model);
        if (!ModelState.IsValid) return View(model);

        var ct = await _db.CuocThis.FindAsync(id);
        if (ct == null) return NotFound();
        ct.TenCuocThi = model.TenCuocThi;
        ct.MoTa = model.MoTa;
        ct.NgayBatDau = model.NgayBatDau;
        ct.NgayKetThuc = model.NgayKetThuc;
        ct.ThoiGianLamBai = model.ThoiGianLamBai;
        ct.SoCauHoi = model.SoCauHoi;
        ct.SoLanThiToiDa = model.SoLanThiToiDa;
        ct.DangMo = model.DangMo;
        await _db.SaveChangesAsync();
        ThongBaoThanhCong("Đã cập nhật cuộc thi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var ct = await _db.CuocThis.FindAsync(id);
        if (ct == null) return NotFound();
        if (await _db.LuotThis.AnyAsync(l => l.MaCuocThi == id))
        {
            ThongBaoLoi("Cuộc thi đã có người tham gia, không thể xóa. Bạn có thể đóng cuộc thi.");
            return RedirectToAction(nameof(Index));
        }
        _db.CuocThis.Remove(ct); // Câu hỏi bị xóa theo (Cascade)
        await _db.SaveChangesAsync();
        ThongBaoThanhCong("Đã xóa cuộc thi.");
        return RedirectToAction(nameof(Index));
    }

    // ================= NGÂN HÀNG CÂU HỎI =================

    public async Task<IActionResult> DanhSachCauHoi(int id)
    {
        var ct = await _db.CuocThis.AsNoTracking()
            .Include(c => c.CauHois)
            .FirstOrDefaultAsync(c => c.MaCuocThi == id);
        if (ct == null) return NotFound();
        return View(ct);
    }

    public async Task<IActionResult> ThemCauHoi(int id)
    {
        var ct = await _db.CuocThis.FindAsync(id);
        if (ct == null) return NotFound();
        ViewBag.CuocThi = ct;
        return View("FormCauHoi", new CauHoi { MaCuocThi = id });
    }

    [HttpPost]
    public async Task<IActionResult> ThemCauHoi(CauHoi model)
    {
        var ct = await _db.CuocThis.FindAsync(model.MaCuocThi);
        if (ct == null) return NotFound();
        if (!ModelState.IsValid)
        {
            ViewBag.CuocThi = ct;
            return View("FormCauHoi", model);
        }

        model.MaCauHoi = 0;
        _db.CauHois.Add(model);
        await _db.SaveChangesAsync();
        ThongBaoThanhCong("Đã thêm câu hỏi.");
        return RedirectToAction(nameof(DanhSachCauHoi), new { id = model.MaCuocThi });
    }

    public async Task<IActionResult> SuaCauHoi(int id)
    {
        var ch = await _db.CauHois.Include(c => c.CuocThi).FirstOrDefaultAsync(c => c.MaCauHoi == id);
        if (ch == null) return NotFound();
        ViewBag.CuocThi = ch.CuocThi;
        return View("FormCauHoi", ch);
    }

    [HttpPost]
    public async Task<IActionResult> SuaCauHoi(int id, CauHoi model)
    {
        if (id != model.MaCauHoi) return BadRequest();
        var ch = await _db.CauHois.Include(c => c.CuocThi).FirstOrDefaultAsync(c => c.MaCauHoi == id);
        if (ch == null) return NotFound();
        if (!ModelState.IsValid)
        {
            ViewBag.CuocThi = ch.CuocThi;
            model.MaCuocThi = ch.MaCuocThi;
            return View("FormCauHoi", model);
        }

        ch.NoiDung = model.NoiDung;
        ch.PhuongAnA = model.PhuongAnA;
        ch.PhuongAnB = model.PhuongAnB;
        ch.PhuongAnC = model.PhuongAnC;
        ch.PhuongAnD = model.PhuongAnD;
        ch.DapAnDung = model.DapAnDung;
        ch.GiaiThich = model.GiaiThich;
        await _db.SaveChangesAsync();
        ThongBaoThanhCong("Đã cập nhật câu hỏi.");
        return RedirectToAction(nameof(DanhSachCauHoi), new { id = ch.MaCuocThi });
    }

    [HttpPost]
    public async Task<IActionResult> XoaCauHoi(int id)
    {
        var ch = await _db.CauHois.FindAsync(id);
        if (ch == null) return NotFound();
        if (await _db.ChiTietLuotThis.AnyAsync(c => c.MaCauHoi == id))
        {
            ThongBaoLoi("Câu hỏi đã xuất hiện trong bài thi của thí sinh, không thể xóa. Hãy sửa nội dung nếu cần.");
        }
        else
        {
            _db.CauHois.Remove(ch);
            await _db.SaveChangesAsync();
            ThongBaoThanhCong("Đã xóa câu hỏi.");
        }
        return RedirectToAction(nameof(DanhSachCauHoi), new { id = ch.MaCuocThi });
    }

    // ================= KẾT QUẢ THI =================

    public async Task<IActionResult> KetQua(int id)
    {
        var ct = await _db.CuocThis.AsNoTracking().FirstOrDefaultAsync(c => c.MaCuocThi == id);
        if (ct == null) return NotFound();

        ViewBag.CuocThi = ct;
        var ds = await _db.LuotThis.AsNoTracking()
            .Include(l => l.User)
            .Where(l => l.MaCuocThi == id && l.DaNop)
            .OrderByDescending(l => l.Diem).ThenBy(l => l.ThoiGianNop)
            .ToListAsync();
        return View(ds);
    }

    private void KiemTraThoiGian(CuocThi model)
    {
        if (model.NgayKetThuc <= model.NgayBatDau)
            ModelState.AddModelError(nameof(CuocThi.NgayKetThuc), "Thời gian kết thúc phải sau thời gian bắt đầu.");
    }
}
