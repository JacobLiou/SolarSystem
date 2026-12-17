using System;
using System.IO;
using System.Linq;
using SolarSystem.Core;
using Xunit;

namespace SolarSystem.Tests;

public class PlanetCatalogTests
{
    private static string RepoRoot =>
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));

    private static string RealJsonPath => Path.Combine(RepoRoot, "src", "data", "planets.json");

    private const string MinimalJson = """
    {
      "epoch": "2026-01-01T00:00:00Z",
      "distanceCompression": { "minPx": 100, "maxPx": 900 },
      "sun": { "name": "Sol", "nameZh": "太阳", "colorHex": "#ffcf7a", "sizePx": 26 },
      "planets": [
        { "name": "A", "nameZh": "甲", "semiMajorAxisAu": 1.0, "periodDays": 100, "colorHex": "#112233", "sizePx": 5, "initialPhaseRad": 0.5 },
        { "name": "B", "nameZh": "乙", "semiMajorAxisAu": 2.0, "periodDays": 200, "colorHex": "#445566", "sizePx": 6 }
      ]
    }
    """;

    [Fact]
    public void RealCatalog_HasEightPlanets_SortedUnique()
    {
        var catalog = PlanetCatalog.LoadFromFile(RealJsonPath);

        Assert.Equal(8, catalog.Planets.Count);
        Assert.Equal(catalog.Planets.Select(p => p.SemiMajorAxisAu).OrderBy(a => a),
            catalog.Planets.Select(p => p.SemiMajorAxisAu));
        Assert.Equal(8, catalog.Planets.Select(p => p.Name).Distinct().Count());
        Assert.All(catalog.Planets, p => Assert.False(string.IsNullOrEmpty(p.NameZh)));
    }

    [Fact]
    public void RealCatalog_CompressionIsMonotonic()
    {
        var catalog = PlanetCatalog.LoadFromFile(RealJsonPath);
        var radii = catalog.Planets.Select(p => catalog.CompressAuToPx(p.SemiMajorAxisAu)).ToArray();

        for (var i = 1; i < radii.Length; i++)
            Assert.True(radii[i] > radii[i - 1], $"压缩半径应单调递增: {radii[i - 1]} -> {radii[i]}");
    }

    [Fact]
    public void RealCatalog_MercuryFasterThanNeptune()
    {
        var catalog = PlanetCatalog.LoadFromFile(RealJsonPath);
        var mercury = catalog.Planets.Single(p => p.Name == "Mercury");
        var neptune = catalog.Planets.Single(p => p.Name == "Neptune");

        Assert.True(mercury.PeriodDays < neptune.PeriodDays / 100,
            $"水星应远快于海王星: {mercury.PeriodDays}d vs {neptune.PeriodDays}d");
    }

    [Fact]
    public void MinimalJson_LoadsAndDefaultsInitialPhase()
    {
        var catalog = PlanetCatalog.FromJson(MinimalJson);

        Assert.Equal(2, catalog.Planets.Count);
        Assert.Equal(0.0, catalog.Planets[1].InitialPhaseRad);
        Assert.Equal(new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), catalog.Epoch);
    }

    [Fact]
    public void LoadFromFile_MissingFile_ThrowsWithClearMessage()
    {
        var ex = Assert.Throws<PlanetCatalogException>(
            () => PlanetCatalog.LoadFromFile(Path.Combine(RepoRoot, "no-such-file.json")));
        Assert.Contains("不存在", ex.Message);
    }

    [Theory]
    [InlineData("\"periodDays\": 100", "\"periodDays\": -100")]
    [InlineData("\"semiMajorAxisAu\": 1.0", "\"semiMajorAxisAu\": -1.0")]
    [InlineData("\"colorHex\": \"#112233\"", "\"colorHex\": \"12345\"")]
    [InlineData("\"sizePx\": 5", "\"sizePx\": 500")]
    [InlineData("\"initialPhaseRad\": 0.5", "\"initialPhaseRad\": 7.0")]
    [InlineData("\"name\": \"A\"", "\"name\": \"B\"")]
    [InlineData("\"minPx\": 100", "\"minPx\": 0")]
    [InlineData("\"maxPx\": 900", "\"maxPx\": 90")]
    [InlineData("\"epoch\": \"2026-01-01T00:00:00Z\"", "\"epoch\": \"not-a-date\"")]
    [InlineData("\"sizePx\": 26", "\"sizePx\": 2")]
    public void Rejects_InvalidField(string valid, string invalid)
        => AssertInvalid(MinimalJson.Replace(valid, invalid));

    [Fact]
    public void Rejects_EmptyPlanets()
    {
        var empty = System.Text.RegularExpressions.Regex.Replace(MinimalJson, @"\[[\s\S]*\]", "[]");
        AssertInvalid(empty);
    }

    [Fact]
    public void Rejects_UnsortedPlanets()
    {
        var swapped = MinimalJson
            .Replace("\"semiMajorAxisAu\": 1.0", "\"semiMajorAxisAu\": 3.0")
            .Replace("\"semiMajorAxisAu\": 2.0", "\"semiMajorAxisAu\": 1.5");
        AssertInvalid(swapped);
    }

    [Fact]
    public void Rejects_MalformedJson()
        => AssertInvalid("{ not json at all");

    private static void AssertInvalid(string json)
    {
        var ex = Assert.Throws<PlanetCatalogException>(() => PlanetCatalog.FromJson(json));
        Assert.False(string.IsNullOrEmpty(ex.Message));
    }
}
