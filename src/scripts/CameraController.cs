using Godot;

namespace SolarSystem.Scripts;

/// <summary>相机契约:docs/spec/data-and-behavior-contract.md §5</summary>
public partial class CameraController : Camera2D
{
    private const float MinZoom = 0.35f;
    private const float MaxZoom = 4.0f;
    private const float DefaultZoom = 0.55f;
    private const float ZoomStepFactor = 1.1f;

    private bool _dragging;
    private Vector2 _lastMousePos;

    public override void _Ready()
    {
        Zoom = Vector2.One * DefaultZoom;
        Position = Vector2.Zero;
        MakeCurrent();
    }

    public override void _Input(InputEvent @event)
    {
        switch (@event)
        {
            case InputEventMouseButton { ButtonIndex: MouseButton.Left } press:
                _dragging = press.Pressed;
                if (_dragging)
                    _lastMousePos = press.Position;
                break;
            case InputEventMouseButton { ButtonIndex: MouseButton.WheelUp, Pressed: true } up:
                ZoomAt(up.Position, ZoomStepFactor);
                break;
            case InputEventMouseButton { ButtonIndex: MouseButton.WheelDown, Pressed: true } down:
                ZoomAt(down.Position, 1f / ZoomStepFactor);
                break;
            case InputEventMouseMotion motion when _dragging:
                Position -= (motion.Position - _lastMousePos) / Zoom;
                _lastMousePos = motion.Position;
                break;
        }
    }

    private void ZoomAt(Vector2 screenPos, float factor)
    {
        var viewportSize = GetViewportRect().Size;
        var oldZoom = Zoom.X;
        var newZoom = Mathf.Clamp(oldZoom * factor, MinZoom, MaxZoom);
        if (Mathf.IsEqualApprox(newZoom, oldZoom))
            return;
        var worldPos = (screenPos - viewportSize / 2f) / oldZoom + Position;
        Zoom = Vector2.One * newZoom;
        Position = worldPos - (screenPos - viewportSize / 2f) / newZoom;
    }
}
