using System.Text.RegularExpressions;

namespace KhongGianVanHoaHCM.Helpers;

public static class YoutubeHelper
{
    // Hỗ trợ các dạng: youtube.com/watch?v=ID, youtu.be/ID, youtube.com/embed/ID, youtube.com/shorts/ID hoặc chỉ ID
    private static readonly Regex MauLienKet = new(
        @"(?:youtube\.com/(?:watch\?(?:.*&)?v=|embed/|shorts/|live/)|youtu\.be/)([A-Za-z0-9_-]{11})",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex MauMaVideo = new(@"^[A-Za-z0-9_-]{11}$", RegexOptions.Compiled);

    public static string? LayMaVideo(string? lienKet)
    {
        if (string.IsNullOrWhiteSpace(lienKet)) return null;
        lienKet = lienKet.Trim();
        if (MauMaVideo.IsMatch(lienKet)) return lienKet;
        var ketQua = MauLienKet.Match(lienKet);
        return ketQua.Success ? ketQua.Groups[1].Value : null;
    }

    public static string AnhThumbnail(string? maVideo) =>
        string.IsNullOrEmpty(maVideo) ? "/images/khung-video.svg" : $"https://img.youtube.com/vi/{maVideo}/hqdefault.jpg";
}
