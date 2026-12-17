namespace SolarSystem.Core;

/// <summary>行星数据契约:docs/spec/data-and-behavior-contract.md §1</summary>
public sealed record PlanetSpec
{
    public required string Name { get; init; }
    public required string NameZh { get; init; }
    public required double SemiMajorAxisAu { get; init; }
    public required double PeriodDays { get; init; }
    public required string ColorHex { get; init; }
    public required float SizePx { get; init; }
    public double InitialPhaseRad { get; init; }
}

/// <summary>恒星数据契约:同上 §1(sun 字段)</summary>
public sealed record SunSpec
{
    public required string Name { get; init; }
    public required string NameZh { get; init; }
    public required string ColorHex { get; init; }
    public required float SizePx { get; init; }
}
