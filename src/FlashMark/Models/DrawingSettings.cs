namespace FlashMark.Models;

using System;
using Avalonia.Media;

public sealed class DrawingSettings
{
    private ToolType _currentTool = ToolType.Pen;
    public ToolType CurrentTool
    {
        get => _currentTool;
        set { _currentTool = value; Changed?.Invoke(); }
    }

    public Color CurrentColor { get; set; } = Color.Parse("#FFBB33");
    public double CurrentWidth { get; set; } = 5;
    public FadeMode FadeMode { get; } = FadeMode.Fading;
    public event Action? Changed;
}
