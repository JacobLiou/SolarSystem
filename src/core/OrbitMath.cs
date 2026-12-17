using System;

namespace SolarSystem.Core;

/// <summary>轨道数学契约:docs/spec/data-and-behavior-contract.md §2/§3</summary>
public static class OrbitMath
{
    public const double TwoPi = Math.PI * 2.0;

    /// <summary>对数距离压缩:spec §2(锚点为动态的目录最小/最大 AU)。</summary>
    public static double CompressAuToPx(double au, double minPx, double maxPx, double minAu, double maxAu)
    {
        if (minAu <= 0 || maxAu < minAu)
            throw new ArgumentOutOfRangeException(nameof(minAu), "压缩锚点非法:要求 0 < minAu ≤ maxAu");
        if (maxAu == minAu)
            return (minPx + maxPx) / 2.0;
        var clamped = Math.Clamp(au, minAu, maxAu);
        return minPx + (maxPx - minPx) * Math.Log(clamped / minAu) / Math.Log(maxAu / minAu);
    }

    /// <summary>轨道角度(rad):spec §3,t 为自纪元起的模拟天数。</summary>
    public static double AngleAt(double simDays, double periodDays, double initialPhaseRad)
    {
        if (periodDays <= 0)
            throw new ArgumentOutOfRangeException(nameof(periodDays), "公转周期必须为正");
        return initialPhaseRad + TwoPi * simDays / periodDays;
    }

    /// <summary>屏幕坐标下的轨道位置:spec §3(屏幕 Y 轴向下,取 −sin 使公转呈逆时针)。</summary>
    public static (double X, double Y) OrbitPosition(double radiusPx, double angleRad)
        => (radiusPx * Math.Cos(angleRad), -radiusPx * Math.Sin(angleRad));
}
