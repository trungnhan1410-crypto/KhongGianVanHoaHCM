using System.ComponentModel.DataAnnotations;
using System.Reflection;
using KhongGianVanHoaHCM.Models;

namespace KhongGianVanHoaHCM.Helpers;

public static class EnumHelper
{
    /// <summary>Lấy tên hiển thị khai báo bằng [Display(Name = ...)] của một giá trị enum.</summary>
    public static string TenHienThi(this Enum giaTri)
    {
        var thanhPhan = giaTri.GetType().GetMember(giaTri.ToString()).FirstOrDefault();
        var display = thanhPhan?.GetCustomAttribute<DisplayAttribute>();
        return display?.GetName() ?? giaTri.ToString();
    }

    /// <summary>Lớp CSS badge Bootstrap theo trạng thái đăng ký làm theo.</summary>
    public static string MauBadge(this TrangThaiDangKy trangThai) => trangThai switch
    {
        TrangThaiDangKy.ChoDuyet => "bg-warning text-dark",
        TrangThaiDangKy.DaDuyet => "bg-primary",
        TrangThaiDangKy.HoanThanh => "bg-success",
        TrangThaiDangKy.KhongDuyet => "bg-secondary",
        _ => "bg-light text-dark"
    };
}
