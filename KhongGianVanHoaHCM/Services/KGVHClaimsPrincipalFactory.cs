using System.Security.Claims;
using KhongGianVanHoaHCM.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace KhongGianVanHoaHCM.Services;

/// <summary>
/// Bổ sung claim "HoTen" vào cookie đăng nhập để hiển thị tên người dùng mà không phải truy vấn CSDL.
/// </summary>
public class KGVHClaimsPrincipalFactory : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>
{
    public const string ClaimHoTen = "HoTen";

    public KGVHClaimsPrincipalFactory(UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager, IOptions<IdentityOptions> options)
        : base(userManager, roleManager, options)
    {
    }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        identity.AddClaim(new Claim(ClaimHoTen, user.HoTen ?? user.Email ?? string.Empty));
        return identity;
    }
}
