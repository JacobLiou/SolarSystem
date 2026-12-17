using System;
using System.IO;
using System.Text.Json;

namespace SolarSystem.Core;

/// <summary>主题数据校验失败:与 PlanetCatalog 同构的错误处理哲学。</summary>
public sealed class ThemeCatalogException : Exception
{
    public ThemeCatalogException(string message) : base(message) { }
}

/// <summary>主题契约:docs/design/sun-and-starfield.md 与 orbit-and-trail-effects.md(字段表)。</summary>
public sealed record ThemeSpec
{
    public required BackgroundSpec Background { get; init; }
    public required StarsSpec Stars { get; init; }
    public SunThemeSpec Sun { get; init; } = new()
    {
        GlowColorHex = "#ff8f3c", GlowDiameterPx = 340, PulsePeriodSec = 4.5, PulseAmount = 0.09
    };
    public PlanetGlowSpec PlanetGlow { get; init; } = new() { Scale = 3.0, Intensity = 0.8 };
    public OrbitsSpec Orbits { get; init; } = new()
    {
        BaseAlpha = 0.32, BrightenWidthDeg = 22.0, BrightenBoost = 1.8, LineWidthPx = 1.2
    };
    public TrailSpec Trail { get; init; } = new() { LengthDeg = 32.0, WidthPx = 1.6, MaxAlpha = 0.75 };
    public required AccentSpec Accent { get; init; }
}

public sealed record BackgroundSpec
{
    public required string Top { get; init; }
    public required string Bottom { get; init; }
}

public sealed record StarsSpec
{
    public required string ColorHex { get; init; }
    public required string BrightColorHex { get; init; }
    public required double CellSizePx { get; init; }
    public required double Density { get; init; }
    public required double MaxSizePx { get; init; }
    public required double TwinkleSpeed { get; init; }
    public required double TwinkleAmount { get; init; }
}

public sealed record SunThemeSpec
{
    public required string GlowColorHex { get; init; }
    public required double GlowDiameterPx { get; init; }
    public required double PulsePeriodSec { get; init; }
    public required double PulseAmount { get; init; }
}

/// <summary>强调色(TASK-004 轨道霓虹 / TASK-005 HUD 消费)。</summary>
public sealed record AccentSpec
{
    public required string PrimaryHex { get; init; }
    public required string SecondaryHex { get; init; }
}

public sealed record PlanetGlowSpec
{
    public required double Scale { get; init; }
    public required double Intensity { get; init; }
}

public sealed record OrbitsSpec
{
    public required double BaseAlpha { get; init; }
    public required double BrightenWidthDeg { get; init; }
    public required double BrightenBoost { get; init; }
    public required double LineWidthPx { get; init; }
}

public sealed record TrailSpec
{
    public required double LengthDeg { get; init; }
    public required double WidthPx { get; init; }
    public required double MaxAlpha { get; init; }
}

/// <summary>主题目录:加载 + 校验。换一份 theme.json 即换一套氛围(V2 主题化通路)。</summary>
public sealed class ThemeCatalog
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public static ThemeSpec LoadFromFile(string path)
    {
        if (!File.Exists(path))
            throw new ThemeCatalogException($"主题文件不存在: {path}");
        return FromJson(File.ReadAllText(path));
    }

    public static ThemeSpec FromJson(string json)
    {
        ThemeDto dto;
        try
        {
            dto = JsonSerializer.Deserialize<ThemeDto>(json, JsonOptions)
                 ?? throw new ThemeCatalogException("JSON 内容为空或根不是对象");
        }
        catch (JsonException ex)
        {
            throw new ThemeCatalogException($"JSON 反序列化失败: {ex.Message}");
        }

        var background = new BackgroundSpec
        {
            Top = RequireHex(dto.Background?.Top, "background.top"),
            Bottom = RequireHex(dto.Background?.Bottom, "background.bottom")
        };

        var stars = dto.Stars ?? throw new ThemeCatalogException("stars 段缺失");
        var starsSpec = new StarsSpec
        {
            ColorHex = RequireHex(stars.ColorHex, "stars.colorHex"),
            BrightColorHex = RequireHex(stars.BrightColorHex, "stars.brightColorHex"),
            CellSizePx = RequireRange(stars.CellSizePx, "stars.cellSizePx", 16, 128),
            Density = RequireRange(stars.Density, "stars.density", 0.01, 1.0),
            MaxSizePx = RequireRange(stars.MaxSizePx, "stars.maxSizePx", 0.5, 4),
            TwinkleSpeed = RequireRange(stars.TwinkleSpeed, "stars.twinkleSpeed", 0.1, 5),
            TwinkleAmount = RequireRange(stars.TwinkleAmount, "stars.twinkleAmount", 0, 1)
        };

        var sun = dto.Sun is null
            ? new SunThemeSpec { GlowColorHex = "#ff8f3c", GlowDiameterPx = 340, PulsePeriodSec = 4.5, PulseAmount = 0.09 }
            : new SunThemeSpec
            {
                GlowColorHex = RequireHex(dto.Sun.GlowColorHex, "sun.glowColorHex"),
                GlowDiameterPx = RequireRange(dto.Sun.GlowDiameterPx, "sun.glowDiameterPx", 64, 1024),
                PulsePeriodSec = RequireRange(dto.Sun.PulsePeriodSec, "sun.pulsePeriodSec", 0.5, 30),
                PulseAmount = RequireRange(dto.Sun.PulseAmount, "sun.pulseAmount", 0, 0.5)
            };

        var planetGlow = dto.PlanetGlow is null
            ? new PlanetGlowSpec { Scale = 3.0, Intensity = 0.8 }
            : new PlanetGlowSpec
            {
                Scale = RequireRange(dto.PlanetGlow.Scale, "planetGlow.scale", 1.5, 8),
                Intensity = RequireRange(dto.PlanetGlow.Intensity, "planetGlow.intensity", 0.1, 3)
            };

        var orbits = dto.Orbits is null
            ? new OrbitsSpec { BaseAlpha = 0.32, BrightenWidthDeg = 22.0, BrightenBoost = 1.8, LineWidthPx = 1.2 }
            : new OrbitsSpec
            {
                BaseAlpha = RequireRange(dto.Orbits.BaseAlpha, "orbits.baseAlpha", 0.05, 1),
                BrightenWidthDeg = RequireRange(dto.Orbits.BrightenWidthDeg, "orbits.brightenWidthDeg", 4, 90),
                BrightenBoost = RequireRange(dto.Orbits.BrightenBoost, "orbits.brightenBoost", 1, 6),
                LineWidthPx = RequireRange(dto.Orbits.LineWidthPx, "orbits.lineWidthPx", 0.5, 4)
            };

        var trail = dto.Trail is null
            ? new TrailSpec { LengthDeg = 32.0, WidthPx = 1.6, MaxAlpha = 0.75 }
            : new TrailSpec
            {
                LengthDeg = RequireRange(dto.Trail.LengthDeg, "trail.lengthDeg", 5, 120),
                WidthPx = RequireRange(dto.Trail.WidthPx, "trail.widthPx", 0.5, 5),
                MaxAlpha = RequireRange(dto.Trail.MaxAlpha, "trail.maxAlpha", 0.1, 1)
            };

        var accent = dto.Accent ?? throw new ThemeCatalogException("accent 段缺失");
        var accentSpec = new AccentSpec
        {
            PrimaryHex = RequireHex(accent.PrimaryHex, "accent.primaryHex"),
            SecondaryHex = RequireHex(accent.SecondaryHex, "accent.secondaryHex")
        };

        return new ThemeSpec
        {
            Background = background, Stars = starsSpec, Sun = sun, PlanetGlow = planetGlow,
            Orbits = orbits, Trail = trail, Accent = accentSpec
        };
    }

    private static string RequireHex(string? hex, string field)
        => ColorFormat.IsValidHex(hex)
            ? hex!
            : throw new ThemeCatalogException($"{field} 非法(应为 #RRGGBB),实际 \"{hex}\"");

    private static double RequireRange(double value, string field, double min, double max)
        => value >= min && value <= max
            ? value
            : throw new ThemeCatalogException($"{field} 应在 [{min}, {max}],实际 {value}");

    private sealed class ThemeDto
    {
        public BackgroundDto? Background { get; set; }
        public StarsDto? Stars { get; set; }
        public SunDto? Sun { get; set; }
        public PlanetGlowDto? PlanetGlow { get; set; }
        public OrbitsDto? Orbits { get; set; }
        public TrailDto? Trail { get; set; }
        public AccentDto? Accent { get; set; }
    }

    private sealed class BackgroundDto
    {
        public string? Top { get; set; }
        public string? Bottom { get; set; }
    }

    private sealed class StarsDto
    {
        public string? ColorHex { get; set; }
        public string? BrightColorHex { get; set; }
        public double CellSizePx { get; set; }
        public double Density { get; set; }
        public double MaxSizePx { get; set; }
        public double TwinkleSpeed { get; set; }
        public double TwinkleAmount { get; set; }
    }

    private sealed class SunDto
    {
        public string? GlowColorHex { get; set; }
        public double GlowDiameterPx { get; set; }
        public double PulsePeriodSec { get; set; }
        public double PulseAmount { get; set; }
    }

    private sealed class PlanetGlowDto
    {
        public double Scale { get; set; }
        public double Intensity { get; set; }
    }

    private sealed class OrbitsDto
    {
        public double BaseAlpha { get; set; }
        public double BrightenWidthDeg { get; set; }
        public double BrightenBoost { get; set; }
        public double LineWidthPx { get; set; }
    }

    private sealed class TrailDto
    {
        public double LengthDeg { get; set; }
        public double WidthPx { get; set; }
        public double MaxAlpha { get; set; }
    }

    private sealed class AccentDto
    {
        public string? PrimaryHex { get; set; }
        public string? SecondaryHex { get; set; }
    }
}
