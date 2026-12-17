using Godot;
using SolarSystem.Core;

namespace SolarSystem.Scripts;

/// <summary>单颗行星节点:核心 + 光晕 shader quad(planet_glow.gdshader),拖尾与轨道由 SolarSystemView 绘制。</summary>
public partial class PlanetNode : Node2D
{
    private static readonly Shader GlowShader = GD.Load<Shader>("res://shaders/planet_glow.gdshader");

    public PlanetSpec Spec { get; private set; } = null!;
    public double CurrentAngleRad { get; set; }

    public static PlanetNode Create(PlanetSpec spec)
        => new() { Spec = spec, Name = spec.Name };

    public void Configure(ThemeSpec theme)
    {
        var glowDiameter = Spec.SizePx * (float)theme.PlanetGlow.Scale * 2f;
        var mat = new ShaderMaterial { Shader = GlowShader };
        mat.SetShaderParameter("core_color", Palette.FromHex(Spec.ColorHex));
        mat.SetShaderParameter("core_radius_px", Spec.SizePx);
        mat.SetShaderParameter("glow_diameter_px", glowDiameter);
        mat.SetShaderParameter("glow_intensity", (float)theme.PlanetGlow.Intensity);
        var glow = new MeshInstance2D
        {
            Mesh = new QuadMesh { Size = new Vector2(glowDiameter, glowDiameter) },
            Material = mat
        };
        AddChild(glow);
    }

    public void SetOrbitPosition(double radiusPx, double angleRad)
    {
        CurrentAngleRad = angleRad;
        var (x, y) = OrbitMath.OrbitPosition(radiusPx, angleRad);
        Position = new Vector2((float)x, (float)y);
    }
}
