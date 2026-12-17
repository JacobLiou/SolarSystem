using Godot;
using SolarSystem.Core;

namespace SolarSystem.Scripts;

/// <summary>深空星域:程序化星星 + 渐变底色。屏幕固定(CanvasLayer -10),不随相机。</summary>
public partial class StarfieldController : ColorRect
{
    private static readonly Shader StarShader = GD.Load<Shader>("res://shaders/starfield.gdshader");

    public override void _Ready()
    {
        Material = new ShaderMaterial { Shader = StarShader };
    }

    public void ApplyTheme(ThemeSpec theme)
    {
        var mat = (ShaderMaterial)Material;
        mat.SetShaderParameter("bg_top", Palette.FromHex(theme.Background.Top));
        mat.SetShaderParameter("bg_bottom", Palette.FromHex(theme.Background.Bottom));
        mat.SetShaderParameter("star_color", Palette.FromHex(theme.Stars.ColorHex));
        mat.SetShaderParameter("bright_star_color", Palette.FromHex(theme.Stars.BrightColorHex));
        mat.SetShaderParameter("cell_size_px", (float)theme.Stars.CellSizePx);
        mat.SetShaderParameter("density", (float)theme.Stars.Density);
        mat.SetShaderParameter("star_max_size_px", (float)theme.Stars.MaxSizePx);
        mat.SetShaderParameter("twinkle_speed", (float)theme.Stars.TwinkleSpeed);
        mat.SetShaderParameter("twinkle_amount", (float)theme.Stars.TwinkleAmount);
    }
}
