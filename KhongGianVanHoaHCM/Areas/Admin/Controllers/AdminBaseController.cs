using KhongGianVanHoaHCM.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KhongGianVanHoaHCM.Areas.Admin.Controllers;

/// <summary>
/// Lớp cơ sở cho mọi controller trang quản trị: thuộc Area "Admin" và chỉ cho phép vai trò Admin.
/// </summary>
[Area("Admin")]
[Authorize(Roles = VaiTro.Admin)]
public abstract class AdminBaseController : Controller
{
    protected void ThongBaoThanhCong(string noiDung) => TempData["ThanhCong"] = noiDung;
    protected void ThongBaoLoi(string noiDung) => TempData["Loi"] = noiDung;
}
