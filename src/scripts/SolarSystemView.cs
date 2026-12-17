using System.Collections.Generic;
using Godot;
using SolarSystem.Core;

namespace SolarSystem.Scripts;

/// <summary>太阳系视图:霓虹轨道 + 局部提亮(能量感应)+ 渐隐拖尾 + 太阳与行星实例化。</summary>
public partial class SolarSystemView : Node2D
{
    private const int OrbitPointCount = 128;
    private const int TrailPointCount = 24;
    private const string DataPath = "res://data/planets.json";

    private readonly List<PlanetNode> _planets = new();

    public PlanetCatalog Catalog { get; private set; } = null!;
    private ThemeSpec _theme = null!;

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
        _theme = theme;
        var sun = new SunNode();
        sun.Configure(Catalog.Sun, theme);
        AddChild(sun);
        MoveChild(sun, 0);
        foreach (var planet in _planets)
            planet.Configure(theme);
    }

    public override void _Draw()
    {
        if (_theme is null)
            return;
        var accent = Palette.FromHex(_theme.Accent.PrimaryHex);
        var baseColor = new Color(accent.R, accent.G, accent.B, (float)_theme.Orbits.BaseAlpha);
        var lineWidth = (float)_theme.Orbits.LineWidthPx;
        var halfBrighten = Mathf.DegToRad((float)_theme.Orbits.BrightenWidthDeg) / 2f;
        var boost = (float)_theme.Orbits.BrightenBoost;
        var segColor = new Color(accent.R * boost, accent.G * boost, accent.B * boost, 1f);
        var trailLength = Mathf.DegToRad((float)_theme.Trail.LengthDeg);
        var trailWidth = (float)_theme.Trail.WidthPx;
        var trailMaxAlpha = (float)_theme.Trail.MaxAlpha;

        foreach (var planet in _planets)
        {
            var r = (float)Catalog.CompressAuToPx(planet.Spec.SemiMajorAxisAu);

            // 基础霓虹轨道
            DrawArc(Vector2.Zero, r, 0, Mathf.Tau, OrbitPointCount, baseColor, lineWidth, true);

            // 局部提亮(能量感应):行星当前位置附近的轨道段(HDR 过驱动触发微泛光)
            var screenAngle = -(float)planet.CurrentAngleRad;
            DrawArc(Vector2.Zero, r, screenAngle - halfBrighten, screenAngle + halfBrighten,
                24, segColor, lineWidth * 1.5f, true);

            // 渐隐拖尾:行星身后弧光,逐顶点透明度渐变
            var planetColor = Palette.FromHex(planet.Spec.ColorHex);
            var points = new Vector2[TrailPointCount];
            var colors = new Color[TrailPointCount];
            for (var i = 0; i < TrailPointCount; i++)
            {
                var t = (float)i / (TrailPointCount - 1);
                var a = planet.CurrentAngleRad - trailLength * (1f - t);
                points[i] = new Vector2(r * Mathf.Cos((float)a), -r * Mathf.Sin((float)a));
                colors[i] = new Color(planetColor.R, planetColor.G, planetColor.B,
                    trailMaxAlpha * Mathf.Pow(t, 1.5f));
            }
            DrawPolylineColors(points, colors, trailWidth, true);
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
        QueueRedraw();
    }
}
