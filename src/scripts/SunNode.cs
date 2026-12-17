using System;
using Godot;
using SolarSystem.Core;

namespace SolarSystem.Scripts;

/// <summary>太阳:核心圆盘 + 多层径向光晕 + 脉动(shader 见 sun_glow.gdshader)。</summary>
public partial class SunNode : MeshInstance2D
{
    private static readonly Shader GlowShader = GD.Load<Shader>("res://shaders/sun_glow.gdshader");

    public void Configure(SunSpec sun, ThemeSpec theme)
    {
        var glowDiameter = MathF.Max((float)theme.Sun.GlowDiameterPx, sun.SizePx * 4f);
        Mesh = new QuadMesh { Size = new Vector2(glowDiameter, glowDiameter) };
        var mat = new ShaderMaterial { Shader = GlowShader };
        mat.SetShaderParameter("core_color", Palette.FromHex(sun.ColorHex));
        mat.SetShaderParameter("glow_color", Palette.FromHex(theme.Sun.GlowColorHex));
        mat.SetShaderParameter("core_radius_px", sun.SizePx);
        mat.SetShaderParameter("glow_diameter_px", glowDiameter);
        mat.SetShaderParameter("pulse_period_sec", (float)theme.Sun.PulsePeriodSec);
        mat.SetShaderParameter("pulse_amount", (float)theme.Sun.PulseAmount);
        Material = mat;
    }
}
