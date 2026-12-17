using System;

namespace SolarSystem.Core;

/// <summary>时钟契约:docs/spec/data-and-behavior-contract.md §4</summary>
public sealed class SimClock
{
    public double Days { get; private set; }
    public double DaysPerSecond { get; set; }
    public bool Paused { get; set; }

    public SimClock(double daysPerSecond = 10.0, double initialDays = 0.0)
    {
        DaysPerSecond = daysPerSecond;
        Days = initialDays;
    }

    public void Advance(double deltaSeconds)
    {
        if (deltaSeconds < 0)
            throw new ArgumentOutOfRangeException(nameof(deltaSeconds), "帧间隔不可为负");
        if (Paused)
            return;
        Days += DaysPerSecond * deltaSeconds;
    }
}
