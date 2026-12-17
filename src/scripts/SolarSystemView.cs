using System.Collections.Generic;
using Godot;
using SolarSystem.Core;

namespace SolarSystem.Scripts;

/// <summary>太阳系视图:加载目录、实例化行星与太阳、绘制轨道。</summary>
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
        if (!Godot.FileAccess.FileExists(DataPath))
            throw new PlanetCatalogException($"数据文件不存在: {DataPath}");
        Catalog = PlanetCatalog.FromJson(Godot.FileAccess.GetFileAsString(DataPath));
        foreach (var spec in Catalog.Planets)
        {
            var node = PlanetNode.Create(spec);
            AddChild(node);
            _planets.Add(node);
        }
    }

    public void ApplyTheme(ThemeSpec theme)
    {
        var sun = new SunNode();
        sun.Configure(Catalog.Sun, theme);
        AddChild(sun);
        MoveChild(sun, 0);
        QueueRedraw();
    }

    public override void _Draw()
    {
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
