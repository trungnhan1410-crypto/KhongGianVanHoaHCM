using KhongGianVanHoaHCM.Data;
using KhongGianVanHoaHCM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Areas.Admin.Controllers;

public class ChuyenMucController : AdminBaseController
{
    private readonly KGVHDbContext _db;

    public ChuyenMucController(KGVHDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var ds = await _db.ChuyenMucs.AsNoTracking()
            .OrderBy(c => c.ThuTu)
            .Select(c => new { ChuyenMuc = c, SoBai = c.BaiViets.Count })
            .ToListAsync();
        ViewBag.SoBai = ds.ToDictionary(x => x.ChuyenMuc.MaChuyenMuc, x => x.SoBai);
        return View(ds.Select(x => x.ChuyenMuc).ToList());
    }

    public IActionResult Create() => View(new ChuyenMuc());

    [HttpPost]
    public async Task<IActionResult> Create(ChuyenMuc model)
    {
        if (await _db.ChuyenMucs.AnyAsync(c => c.TenChuyenMuc == model.TenChuyenMuc))
            ModelState.AddModelError(nameof(model.TenChuyenMuc), "Tên chuyên mục đã tồn tại.");
        if (!ModelState.IsValid) return View(model);

        _db.ChuyenMucs.Add(model);
        await _db.SaveChangesAsync();
        ThongBaoThanhCong("Đã thêm chuyên mục.");
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var cm = await _db.ChuyenMucs.FindAsync(id);
        return cm == null ? NotFound() : View(cm);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, ChuyenMuc model)
    {
        if (id != model.MaChuyenMuc) return BadRequest();
        if (await _db.ChuyenMucs.AnyAsync(c => c.TenChuyenMuc == model.TenChuyenMuc && c.MaChuyenMuc != id))
            ModelState.AddModelError(nameof(model.TenChuyenMuc), "Tên chuyên mục đã tồn tại.");
        if (!ModelState.IsValid) return View(model);

        var cm = await _db.ChuyenMucs.FindAsync(id);
        if (cm == null) return NotFound();
        cm.TenChuyenMuc = model.TenChuyenMuc;
        cm.MoTa = model.MoTa;
        cm.ThuTu = model.ThuTu;
        cm.HienThi = model.HienThi;
        await _db.SaveChangesAsync();

        ThongBaoThanhCong("Đã cập nhật chuyên mục.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var cm = await _db.ChuyenMucs.FindAsync(id);
        if (cm == null) return NotFound();

        if (await _db.BaiViets.AnyAsync(b => b.MaChuyenMuc == id))
        {
            ThongBaoLoi("Không thể xóa chuyên mục đang có bài viết. Hãy chuyển hoặc xóa bài viết trước.");
            return RedirectToAction(nameof(Index));
        }

        _db.ChuyenMucs.Remove(cm);
        await _db.SaveChangesAsync();
        ThongBaoThanhCong("Đã xóa chuyên mục.");
        return RedirectToAction(nameof(Index));
    }
}
