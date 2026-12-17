using System;
using System.IO;
using SolarSystem.Core;
using Xunit;

namespace SolarSystem.Tests;

public class ThemeCatalogTests
{
    private static string RepoRoot =>
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));

    private static string RealThemePath => Path.Combine(RepoRoot, "src", "data", "theme.json");

    private const string MinimalJson = """
    {
      "background": { "top": "#070b16", "bottom": "#02030a" },
      "stars": { "colorHex": "#cfe4ff", "brightColorHex": "#fff8ec", "cellSizePx": 44, "density": 0.32, "maxSizePx": 1.8, "twinkleSpeed": 1.1, "twinkleAmount": 0.4 },
      "sun": { "glowColorHex": "#ff8f3c", "glowDiameterPx": 340, "pulsePeriodSec": 4.5, "pulseAmount": 0.09 },
      "accent": { "primaryHex": "#39d3c8", "secondaryHex": "#8a7dff" }
    }
    """;

    private const string SunSection = "\"sun\": { \"glowColorHex\": \"#ff8f3c\", \"glowDiameterPx\": 340, \"pulsePeriodSec\": 4.5, \"pulseAmount\": 0.09 },";

    private const string StarsSection = "\"stars\": { \"colorHex\": \"#cfe4ff\", \"brightColorHex\": \"#fff8ec\", \"cellSizePx\": 44, \"density\": 0.32, \"maxSizePx\": 1.8, \"twinkleSpeed\": 1.1, \"twinkleAmount\": 0.4 },";

    private const string FullJson = """
    {
      "background": { "top": "#070b16", "bottom": "#02030a" },
      "stars": { "colorHex": "#cfe4ff", "brightColorHex": "#fff8ec", "cellSizePx": 44, "density": 0.32, "maxSizePx": 1.8, "twinkleSpeed": 1.1, "twinkleAmount": 0.4 },
      "sun": { "glowColorHex": "#ff8f3c", "glowDiameterPx": 340, "pulsePeriodSec": 4.5, "pulseAmount": 0.09 },
      "planetGlow": { "scale": 3.0, "intensity": 0.8 },
      "orbits": { "baseAlpha": 0.32, "brightenWidthDeg": 22.0, "brightenBoost": 1.8, "lineWidthPx": 1.2 },
      "trail": { "lengthDeg": 32.0, "widthPx": 1.6, "maxAlpha": 0.75 },
      "accent": { "primaryHex": "#39d3c8", "secondaryHex": "#8a7dff" }
    }
    """;

    [Fact]
    public void RealTheme_LoadsAndValid()
    {
        var theme = ThemeCatalog.LoadFromFile(RealThemePath);

        Assert.Matches("^#[0-9A-Fa-f]{6}$", theme.Background.Top);
        Assert.InRange(theme.Stars.Density, 0.01, 1.0);
        Assert.InRange(theme.Sun.PulsePeriodSec, 0.5, 30);
        Assert.InRange(theme.Sun.GlowDiameterPx, 64, 1024);
        Assert.Matches("^#[0-9A-Fa-f]{6}$", theme.Accent.PrimaryHex);
        Assert.Matches("^#[0-9A-Fa-f]{6}$", theme.Accent.SecondaryHex);
    }

    [Fact]
    public void MinimalJson_Loads()
    {
        var theme = ThemeCatalog.FromJson(MinimalJson);

        Assert.Equal("#070b16", theme.Background.Top);
        Assert.Equal(44.0, theme.Stars.CellSizePx);
        Assert.Equal("#ff8f3c", theme.Sun.GlowColorHex);
    }

    [Fact]
    public void MissingSunSection_FallsBackToDefaults()
    {
        var theme = ThemeCatalog.FromJson(MinimalJson.Replace(SunSection, ""));

        Assert.Equal("#ff8f3c", theme.Sun.GlowColorHex);
        Assert.Equal(340.0, theme.Sun.GlowDiameterPx);
        Assert.Equal(4.5, theme.Sun.PulsePeriodSec);
    }

    [Fact]
    public void VisualSections_LoadFromJson()
    {
        var theme = ThemeCatalog.FromJson(FullJson);

        Assert.Equal(3.0, theme.PlanetGlow.Scale);
        Assert.Equal(0.8, theme.PlanetGlow.Intensity);
        Assert.Equal(22.0, theme.Orbits.BrightenWidthDeg);
        Assert.Equal(1.8, theme.Orbits.BrightenBoost);
        Assert.Equal(32.0, theme.Trail.LengthDeg);
        Assert.Equal(0.75, theme.Trail.MaxAlpha);
    }

    [Fact]
    public void MissingVisualSections_FallBackToDefaults()
    {
        var theme = ThemeCatalog.FromJson(MinimalJson);

        Assert.Equal(3.0, theme.PlanetGlow.Scale);
        Assert.Equal(0.32, theme.Orbits.BaseAlpha);
        Assert.Equal(22.0, theme.Orbits.BrightenWidthDeg);
        Assert.Equal(1.6, theme.Trail.WidthPx);
        Assert.Equal(0.75, theme.Trail.MaxAlpha);
    }

    [Theory]
    [InlineData("\"scale\": 3.0", "\"scale\": 1.0")]
    [InlineData("\"intensity\": 0.8", "\"intensity\": 9")]
    [InlineData("\"baseAlpha\": 0.32", "\"baseAlpha\": 0.01")]
    [InlineData("\"brightenWidthDeg\": 22.0", "\"brightenWidthDeg\": 2")]
    [InlineData("\"brightenBoost\": 1.8", "\"brightenBoost\": 9")]
    [InlineData("\"lengthDeg\": 32.0", "\"lengthDeg\": 200")]
    [InlineData("\"widthPx\": 1.6", "\"widthPx\": 9")]
    [InlineData("\"maxAlpha\": 0.75", "\"maxAlpha\": 0.01")]
    public void Rejects_InvalidVisualValues(string valid, string invalid)
        => Assert.Throws<ThemeCatalogException>(() => ThemeCatalog.FromJson(FullJson.Replace(valid, invalid)));

    [Fact]
    public void LoadFromFile_MissingFile_Throws()
        => Assert.Throws<ThemeCatalogException>(
            () => ThemeCatalog.LoadFromFile(Path.Combine(RepoRoot, "no-theme.json")));

    [Theory]
    [InlineData("\"top\": \"#070b16\"", "\"top\": \"070b16\"")]
    [InlineData("\"cellSizePx\": 44", "\"cellSizePx\": 8")]
    [InlineData("\"density\": 0.32", "\"density\": 1.5")]
    [InlineData("\"maxSizePx\": 1.8", "\"maxSizePx\": 9")]
    [InlineData("\"twinkleSpeed\": 1.1", "\"twinkleSpeed\": 9")]
    [InlineData("\"twinkleAmount\": 0.4", "\"twinkleAmount\": 2")]
    [InlineData("\"glowDiameterPx\": 340", "\"glowDiameterPx\": 32")]
    [InlineData("\"pulsePeriodSec\": 4.5", "\"pulsePeriodSec\": 0.1")]
    [InlineData("\"pulseAmount\": 0.09", "\"pulseAmount\": 0.9")]
    [InlineData("\"primaryHex\": \"#39d3c8\"", "\"primaryHex\": \"nope\"")]
    public void Rejects_InvalidValues(string valid, string invalid)
    {
        var json = MinimalJson.Replace(valid, invalid);
        var ex = Assert.Throws<ThemeCatalogException>(() => ThemeCatalog.FromJson(json));
        Assert.False(string.IsNullOrEmpty(ex.Message));
    }

    [Fact]
    public void Rejects_MissingStarsSection()
        => Assert.Throws<ThemeCatalogException>(() => ThemeCatalog.FromJson(MinimalJson.Replace(StarsSection, "")));

    [Fact]
    public void Rejects_MalformedJson()
        => Assert.Throws<ThemeCatalogException>(() => ThemeCatalog.FromJson("{ broken"));
}
