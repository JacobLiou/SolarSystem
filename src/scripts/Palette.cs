using Godot;

namespace SolarSystem.Scripts;

/// <summary>十六进制颜色(#RRGGBB)→ Godot Color。数据契约已保证格式合法。</summary>
public static class Palette
{
    public static Color FromHex(string hex)
        => Color.FromHtml(hex.TrimStart('#'));
}
