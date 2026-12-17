using System.Text.RegularExpressions;

namespace SolarSystem.Core;

/// <summary>十六进制颜色校验(#RRGGBB),行星目录与主题目录共用。</summary>
public static class ColorFormat
{
    private static readonly Regex HexPattern = new("^#[0-9A-Fa-f]{6}$", RegexOptions.Compiled);

    public static bool IsValidHex(string? hex)
        => hex is not null && HexPattern.IsMatch(hex);
}
