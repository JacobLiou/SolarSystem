using Godot;
using SolarSystem.Core;

namespace SolarSystem.Scripts;

public partial class Main : Node2D
{
    private const double DefaultDaysPerSecond = 10.0;
    private const ulong SelfCheckIntervalFrames = 300;

    private SimClock _clock = null!;
    private SolarSystemView _view = null!;
    private ulong _frames;

    public override void _Ready()
    {
        GD.Print($"Solar Orrery online — runtime: {System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}");
        _view = GetNode<SolarSystemView>("World/SolarSystemView");
        _clock = new SimClock(DefaultDaysPerSecond);
        GD.Print($"[SimClock] 初始化: 倍率 {DefaultDaysPerSecond} 天/秒, 纪元 {_view.Catalog.Epoch:yyyy-MM-dd}, 行星 {_view.Catalog.Planets.Count} 颗");
    }

    public override void _Process(double delta)
    {
        _clock.Advance(delta);
        _view.UpdatePositions(_clock.Days);
        _frames++;
        if (_frames % SelfCheckIntervalFrames != 0)
            return;
        GD.Print($"[SimClock] frame={_frames} day={_clock.Days:F1} rate={_clock.DaysPerSecond:F0}d/s paused={_clock.Paused}");
    }
}
