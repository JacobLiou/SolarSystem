using Godot;

namespace SolarSystem.Scripts;

public partial class Main : Node2D
{
    public override void _Ready()
    {
        GD.Print($"Solar Orrery online — runtime: {System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}");
    }
}
