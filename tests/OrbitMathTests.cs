using System;
using SolarSystem.Core;
using Xunit;

namespace SolarSystem.Tests;

public class OrbitMathTests
{
    private const double MinPx = 100;
    private const double MaxPx = 900;
    private const double MinAu = 0.387;
    private const double MaxAu = 30.069;

    [Fact]
    public void Compress_MinAu_MapsToMinPx()
        => Assert.Equal(MinPx, OrbitMath.CompressAuToPx(MinAu, MinPx, MaxPx, MinAu, MaxAu), 9);

    [Fact]
    public void Compress_MaxAu_MapsToMaxPx()
        => Assert.Equal(MaxPx, OrbitMath.CompressAuToPx(MaxAu, MinPx, MaxPx, MinAu, MaxAu), 9);

    [Fact]
    public void Compress_SingleAnchor_MapsToMidpoint()
        => Assert.Equal((MinPx + MaxPx) / 2, OrbitMath.CompressAuToPx(1.0, MinPx, MaxPx, 2.0, 2.0), 9);

    [Fact]
    public void Compress_ClampsOutOfRangeAu()
    {
        Assert.Equal(MinPx, OrbitMath.CompressAuToPx(0.01, MinPx, MaxPx, MinAu, MaxAu), 9);
        Assert.Equal(MaxPx, OrbitMath.CompressAuToPx(999, MinPx, MaxPx, MinAu, MaxAu), 9);
    }

    [Fact]
    public void Compress_IsMonotonicAcrossRange()
    {
        var previous = double.NegativeInfinity;
        for (var au = MinAu; au <= MaxAu; au += 0.5)
        {
            var r = OrbitMath.CompressAuToPx(au, MinPx, MaxPx, MinAu, MaxAu);
            Assert.True(r > previous, $"au={au} 时压缩半径应递增");
            previous = r;
        }
    }

    [Fact]
    public void Compress_RejectsInvalidAnchors()
        => Assert.Throws<ArgumentOutOfRangeException>(
            () => OrbitMath.CompressAuToPx(1.0, MinPx, MaxPx, -1, MaxAu));

    [Theory]
    [InlineData(0.0, 0.5, 365.25, 0.5)]
    [InlineData(365.25, 0.5, 365.25, 0.5 + 2 * Math.PI)]
    [InlineData(182.625, 0.0, 365.25, Math.PI)]
    [InlineData(-365.25, 1.0, 365.25, 1.0 - 2 * Math.PI)]
    public void AngleAt_FollowsContract(double simDays, double phase, double periodDays, double expected)
        => Assert.Equal(expected, OrbitMath.AngleAt(simDays, periodDays, phase), 9);

    [Fact]
    public void AngleAt_RejectsNonPositivePeriod()
        => Assert.Throws<ArgumentOutOfRangeException>(
            () => OrbitMath.AngleAt(0, 0, -5));

    [Fact]
    public void OrbitPosition_QuarterTurn_IsScreenUp()
    {
        var (x, y) = OrbitMath.OrbitPosition(1.0, Math.PI / 2);
        Assert.Equal(0, x, 9);
        Assert.Equal(-1, y, 9);
    }

    [Fact]
    public void OrbitPosition_OnRadius()
    {
        var (x, y) = OrbitMath.OrbitPosition(250.0, 0.7);
        Assert.Equal(250.0, Math.Sqrt(x * x + y * y), 6);
    }
}
