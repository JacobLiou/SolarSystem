using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SolarSystem.Core;

/// <summary>数据校验失败(spec §1.3):宁可崩溃,不要错误的宇宙。</summary>
public sealed class PlanetCatalogException : Exception
{
    public PlanetCatalogException(string message) : base(message) { }
}

/// <summary>行星目录:加载 + 校验 + 压缩(spec §1/§2)。</summary>
public sealed class PlanetCatalog
{
    private static readonly Regex HexPattern = new("^#[0-9A-Fa-f]{6}$", RegexOptions.Compiled);
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public IReadOnlyList<PlanetSpec> Planets { get; }
    public SunSpec Sun { get; }
    public double MinPx { get; }
    public double MaxPx { get; }
    public DateTime Epoch { get; }
    public double MinAu { get; }
    public double MaxAu { get; }

    private PlanetCatalog(IReadOnlyList<PlanetSpec> planets, SunSpec sun, double minPx, double maxPx, DateTime epoch)
    {
        Planets = planets;
        Sun = sun;
        MinPx = minPx;
        MaxPx = maxPx;
        Epoch = epoch;
        MinAu = planets.Min(p => p.SemiMajorAxisAu);
        MaxAu = planets.Max(p => p.SemiMajorAxisAu);
    }

    public static PlanetCatalog LoadFromFile(string path)
    {
        if (!File.Exists(path))
            throw new PlanetCatalogException($"数据文件不存在: {path}");
        return FromJson(File.ReadAllText(path));
    }

    public static PlanetCatalog FromJson(string json)
    {
        CatalogDto dto;
        try
        {
            dto = JsonSerializer.Deserialize<CatalogDto>(json, JsonOptions)
                 ?? throw new PlanetCatalogException("JSON 内容为空或根不是对象");
        }
        catch (JsonException ex)
        {
            throw new PlanetCatalogException($"JSON 反序列化失败: {ex.Message}");
        }

        var planets = dto.Planets ?? new List<PlanetDto>();
        if (planets.Count == 0)
            throw new PlanetCatalogException("planets 不能为空");

        var minPx = dto.DistanceCompression?.MinPx ?? 0;
        var maxPx = dto.DistanceCompression?.MaxPx ?? 0;
        if (minPx <= 0 || maxPx <= minPx || maxPx > 2048)
            throw new PlanetCatalogException($"distanceCompression 非法: 要求 0 < minPx < maxPx ≤ 2048,实际 minPx={minPx}, maxPx={maxPx}");

        var sun = ValidateSun(dto.Sun);
        var specs = new List<PlanetSpec>(planets.Count);
        for (var i = 0; i < planets.Count; i++)
        {
            var p = planets[i];
            var label = $"planets[{i}]{(string.IsNullOrEmpty(p.Name) ? "" : $" ({p.Name})")}";
            if (string.IsNullOrWhiteSpace(p.Name))
                throw new PlanetCatalogException($"{label}: name 不能为空");
            if (string.IsNullOrWhiteSpace(p.NameZh))
                throw new PlanetCatalogException($"{label}: nameZh 不能为空");
            if (p.SemiMajorAxisAu <= 0)
                throw new PlanetCatalogException($"{label}: semiMajorAxisAu 必须 > 0,实际 {p.SemiMajorAxisAu}");
            if (p.PeriodDays <= 0)
                throw new PlanetCatalogException($"{label}: periodDays 必须 > 0,实际 {p.PeriodDays}");
            if (!HexPattern.IsMatch(p.ColorHex ?? ""))
                throw new PlanetCatalogException($"{label}: colorHex 非法(应为 #RRGGBB),实际 \"{p.ColorHex}\"");
            if (p.SizePx < 1 || p.SizePx > 50)
                throw new PlanetCatalogException($"{label}: sizePx 应在 [1, 50],实际 {p.SizePx}");
            if (p.InitialPhaseRad < 0 || p.InitialPhaseRad >= TwoPi)
                throw new PlanetCatalogException($"{label}: initialPhaseRad 应在 [0, 2π),实际 {p.InitialPhaseRad}");
            if (i > 0 && p.SemiMajorAxisAu <= specs[i - 1].SemiMajorAxisAu)
                throw new PlanetCatalogException($"{label}: semiMajorAxisAu 必须严格升序排列(实际 {p.SemiMajorAxisAu} ≤ {specs[i - 1].SemiMajorAxisAu})");
            if (specs.Any(s => s.Name == p.Name))
                throw new PlanetCatalogException($"{label}: name 重复 \"{p.Name}\"");
            specs.Add(new PlanetSpec
            {
                Name = p.Name,
                NameZh = p.NameZh!,
                SemiMajorAxisAu = p.SemiMajorAxisAu,
                PeriodDays = p.PeriodDays,
                ColorHex = p.ColorHex!,
                SizePx = p.SizePx,
                InitialPhaseRad = p.InitialPhaseRad
            });
        }

        if (!DateTime.TryParse(dto.Epoch, null, System.Globalization.DateTimeStyles.AdjustToUniversal, out var epoch))
            throw new PlanetCatalogException($"epoch 非法(ISO 8601),实际 \"{dto.Epoch}\"");

        return new PlanetCatalog(specs, sun, minPx, maxPx, epoch);
    }

    /// <summary>压缩半径(spec §2),锚点取目录最小/最大 AU。</summary>
    public double CompressAuToPx(double au)
        => OrbitMath.CompressAuToPx(au, MinPx, MaxPx, MinAu, MaxAu);

    private const double TwoPi = Math.PI * 2.0;

    private static SunSpec ValidateSun(SunDto? sun)
    {
        if (sun is null)
            throw new PlanetCatalogException("sun 不能缺失");
        if (string.IsNullOrWhiteSpace(sun.Name) || string.IsNullOrWhiteSpace(sun.NameZh))
            throw new PlanetCatalogException("sun.name / sun.nameZh 不能为空");
        if (!HexPattern.IsMatch(sun.ColorHex ?? ""))
            throw new PlanetCatalogException($"sun.colorHex 非法(应为 #RRGGBB),实际 \"{sun.ColorHex}\"");
        if (sun.SizePx < 4 || sun.SizePx > 64)
            throw new PlanetCatalogException($"sun.sizePx 应在 [4, 64],实际 {sun.SizePx}");
        return new SunSpec { Name = sun.Name, NameZh = sun.NameZh!, ColorHex = sun.ColorHex!, SizePx = sun.SizePx };
    }

    private sealed class CatalogDto
    {
        public string? Epoch { get; set; }
        public CompressionDto? DistanceCompression { get; set; }
        public SunDto? Sun { get; set; }
        public List<PlanetDto>? Planets { get; set; }
    }

    private sealed class CompressionDto
    {
        public double MinPx { get; set; }
        public double MaxPx { get; set; }
    }

    private sealed class SunDto
    {
        public string? Name { get; set; }
        public string? NameZh { get; set; }
        public string? ColorHex { get; set; }
        public float SizePx { get; set; }
    }

    private sealed class PlanetDto
    {
        public string? Name { get; set; }
        public string? NameZh { get; set; }
        public double SemiMajorAxisAu { get; set; }
        public double PeriodDays { get; set; }
        public string? ColorHex { get; set; }
        public float SizePx { get; set; }
        public double InitialPhaseRad { get; set; }
    }
}
