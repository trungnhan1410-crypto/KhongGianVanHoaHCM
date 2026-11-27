using KhongGianVanHoaHCM.Data;
using KhongGianVanHoaHCM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Areas.Admin.Controllers;

public class SuKienController : AdminBaseController
{
    private readonly KGVHDbContext _db;

    public SuKienController(KGVHDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var ds = await _db.SuKiens.AsNoTracking().OrderBy(s => s.Nam).ThenBy(s => s.ThuTu).ToListAsync();
        return View(ds);
    }

    public IActionResult Create() => View(new SuKien { Nam = 1945 });

    [HttpPost]
    public async Task<IActionResult> Create(SuKien model)
    {
        if (!ModelState.IsValid) return View(model);
        model.MaSuKien = 0;
        _db.SuKiens.Add(model);
        await _db.SaveChangesAsync();
        ThongBaoThanhCong("Đã thêm sự kiện.");
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var sk = await _db.SuKiens.FindAsync(id);
        return sk == null ? NotFound() : View(sk);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, SuKien model)
    {
        if (id != model.MaSuKien) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        var sk = await _db.SuKiens.FindAsync(id);
        if (sk == null) return NotFound();
        sk.Nam = model.Nam;
        sk.ThoiGian = model.ThoiGian;
        sk.TieuDe = model.TieuDe;
        sk.MoTa = model.MoTa;
        sk.ThuTu = model.ThuTu;
        await _db.SaveChangesAsync();
        ThongBaoThanhCong("Đã cập nhật sự kiện.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var sk = await _db.SuKiens.FindAsync(id);
        if (sk == null) return NotFound();
        _db.SuKiens.Remove(sk);
        await _db.SaveChangesAsync();
        ThongBaoThanhCong("Đã xóa sự kiện.");
        return RedirectToAction(nameof(Index));
    }
}
