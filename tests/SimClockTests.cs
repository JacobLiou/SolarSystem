using System;
using SolarSystem.Core;
using Xunit;

namespace SolarSystem.Tests;

public class SimClockTests
{
    [Fact]
    public void Advance_AppliesRate()
    {
        var clock = new SimClock(daysPerSecond: 10.0);
        clock.Advance(2.0);
        Assert.Equal(20.0, clock.Days, 9);
    }

    [Fact]
    public void Advance_AccumulatesAcrossCalls()
    {
        var clock = new SimClock(daysPerSecond: 10.0);
        clock.Advance(1.0);
        clock.Advance(1.5);
        Assert.Equal(25.0, clock.Days, 9);
    }

    [Fact]
    public void Paused_DoesNotAdvance()
    {
        var clock = new SimClock(daysPerSecond: 10.0) { Paused = true };
        clock.Advance(5.0);
        Assert.Equal(0.0, clock.Days, 9);
    }

    [Fact]
    public void NegativeRate_ReversesTime()
    {
        var clock = new SimClock(daysPerSecond: -5.0, initialDays: 100.0);
        clock.Advance(2.0);
        Assert.Equal(90.0, clock.Days, 9);
    }

    [Fact]
    public void Advance_RejectsNegativeDelta()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new SimClock().Advance(-0.01));

    [Fact]
    public void InitialDays_IsRespected()
    {
        var clock = new SimClock(1.0, initialDays: 42.0);
        Assert.Equal(42.0, clock.Days, 9);
    }
}
