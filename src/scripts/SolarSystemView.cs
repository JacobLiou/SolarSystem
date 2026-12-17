using System.Collections.Generic;
using Godot;
using SolarSystem.Core;

namespace SolarSystem.Scripts;

/// <summary>太阳系视图:加载目录、实例化行星、绘制轨道与太阳(spec §6 占位渲染)。</summary>
public partial class SolarSystemView : Node2D
{
    private const int OrbitPointCount = 128;
    private const float OrbitLineWidthPx = 1.0f;
    private const string DataPath = "res://data/planets.json";

    private static readonly Color OrbitLineColor = new(1f, 1f, 1f, 0.25f);

    private readonly List<PlanetNode> _planets = new();

    public PlanetCatalog Catalog { get; private set; } = null!;

    public override void _Ready()
    {
        if (!FileAccess.FileExists(DataPath))
            throw new PlanetCatalogException($"数据文件不存在: {DataPath}");
        Catalog = PlanetCatalog.FromJson(FileAccess.GetFileAsString(DataPath));
        foreach (var spec in Catalog.Planets)
        {
            var node = PlanetNode.Create(spec);
            AddChild(node);
            _planets.Add(node);
        }
    }

    public override void _Draw()
    {
        DrawCircle(Vector2.Zero, Catalog.Sun.SizePx, Palette.FromHex(Catalog.Sun.ColorHex));
        foreach (var planet in _planets)
        {
            var radius = (float)Catalog.CompressAuToPx(planet.Spec.SemiMajorAxisAu);
            DrawArc(Vector2.Zero, radius, 0, Mathf.Tau, OrbitPointCount, OrbitLineColor, OrbitLineWidthPx, true);
        }
    }

    public void UpdatePositions(double simDays)
    {
        foreach (var planet in _planets)
        {
            var radius = Catalog.CompressAuToPx(planet.Spec.SemiMajorAxisAu);
            var angle = OrbitMath.AngleAt(simDays, planet.Spec.PeriodDays, planet.Spec.InitialPhaseRad);
            planet.SetOrbitPosition(radius, angle);
        }
    }
}
