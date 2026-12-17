using Godot;
using SolarSystem.Core;

namespace SolarSystem.Scripts;

/// <summary>单颗行星节点(运行时由 json 实例化;TASK-003/004 接管视觉)。</summary>
public partial class PlanetNode : Node2D
{
    public PlanetSpec Spec { get; private set; } = null!;

    public static PlanetNode Create(PlanetSpec spec)
    {
        var node = new PlanetNode { Spec = spec, Name = spec.Name };
        return node;
    }

    public void SetOrbitPosition(double radiusPx, double angleRad)
    {
        var (x, y) = OrbitMath.OrbitPosition(radiusPx, angleRad);
        Position = new Vector2((float)x, (float)y);
    }

    public override void _Draw()
    {
        DrawCircle(Vector2.Zero, Spec.SizePx, Palette.FromHex(Spec.ColorHex));
    }
}
