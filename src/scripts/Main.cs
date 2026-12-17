using Godot;
using SolarSystem.Core;

namespace SolarSystem.Scripts;

public partial class Main : Node2D
{
    private const double DefaultDaysPerSecond = 10.0;
    private const ulong SelfCheckIntervalFrames = 300;
    private const ulong ScreenshotFrame = 120;
    private const string ThemePath = "res://data/theme.json";

    private SimClock _clock = null!;
    private SolarSystemView _view = null!;
    private StarfieldController _starfield = null!;
    private string? _screenshotPath;
    private ulong _frames;

    public override void _Ready()
    {
        GD.Print($"Solar Orrery online — runtime: {System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}");

        var theme = LoadTheme();
        _starfield = GetNode<StarfieldController>("Starfield/Background");
        _starfield.ApplyTheme(theme);
        _view = GetNode<SolarSystemView>("World/SolarSystemView");
        _view.ApplyTheme(theme);

        _clock = new SimClock(DefaultDaysPerSecond);
        var screenshotPath = OS.GetEnvironment("ORRERY_SCREENSHOT");
        _screenshotPath = string.IsNullOrEmpty(screenshotPath) ? null : screenshotPath;
        GD.Print($"[SimClock] 初始化: 倍率 {DefaultDaysPerSecond} 天/秒, 纪元 {_view.Catalog.Epoch:yyyy-MM-dd}, 行星 {_view.Catalog.Planets.Count} 颗");
    }

    public override void _Process(double delta)
    {
        _clock.Advance(delta);
        _view.UpdatePositions(_clock.Days);
        _frames++;
        if (_frames % SelfCheckIntervalFrames == 0)
            GD.Print($"[SimClock] frame={_frames} day={_clock.Days:F1} rate={_clock.DaysPerSecond:F0}d/s paused={_clock.Paused}");
        if (_screenshotPath is not null && _frames == ScreenshotFrame)
            CaptureScreenshotAndQuit();
    }

    private ThemeSpec LoadTheme()
    {
        if (!Godot.FileAccess.FileExists(ThemePath))
            throw new ThemeCatalogException($"主题文件不存在: {ThemePath}");
        return ThemeCatalog.FromJson(Godot.FileAccess.GetFileAsString(ThemePath));
    }

    /// <summary>视觉证据采集:设置 ORRERY_SCREENSHOT=path,第 120 帧截图后退出。
    /// hdr_2d 开启时 viewport 缓冲是线性空间,保存前转 sRGB 以忠实于屏幕所见。
    /// 注意:OS.GetEnvironment 未设置时返回 ""(非 null),必须用 IsNullOrEmpty 判空。</summary>
    private async void CaptureScreenshotAndQuit()
    {
        var path = _screenshotPath;
        _screenshotPath = null;
        await ToSignal(RenderingServer.Singleton, "frame_post_draw");
        try
        {
            var image = GetViewport().GetTexture().GetImage();
            ConvertLinearToSrgb(image);
            image.SavePng(path);
            GD.Print($"[Screenshot] saved: {path}");
        }
        catch (Exception ex)
        {
            GD.PushError($"[Screenshot] failed: {ex.Message}");
            return;
        }
        GetTree().Quit();
    }

    private static void ConvertLinearToSrgb(Image image)
    {
        for (var y = 0; y < image.GetHeight(); y++)
            for (var x = 0; x < image.GetWidth(); x++)
            {
                var c = image.GetPixel(x, y);
                image.SetPixel(x, y, new Color(ToSrgb(c.R), ToSrgb(c.G), ToSrgb(c.B), c.A));
            }
    }

    private static float ToSrgb(float v)
        => v <= 0.0031308f ? v * 12.92f : 1.055f * MathF.Pow(v, 1f / 2.4f) - 0.055f;
}
