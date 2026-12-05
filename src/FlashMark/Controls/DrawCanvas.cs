namespace FlashMark.Controls;

using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using FlashMark.Models;
using FlashMark.Services;
using FlashMark.Tools;
using FlashMark.Views;

public class DrawCanvas : Control
{
    private Stroke? _currentStroke;
    private IPointer? _drawingPointer;
    private readonly FadeEngine _fadeEngine;
    private readonly Dictionary<ToolType, ITool> _tools;
    private readonly PieMenu _pieMenu;

    public AppState State { get; }
    public DrawingSettings Settings { get; set; } = new();

    public DrawCanvas()
    {
        State = new AppState { IsActive = false };
        _fadeEngine = new FadeEngine(State, InvalidateVisual);
        ClipToBounds = true;
        Focusable = true;

        var penTool = new PenTool();
        var arrowTool = new ArrowTool();
        var shapeTool = new ShapeTool();
        var eraserTool = new EraserTool();
        eraserTool.SetState(State);

        _tools = new Dictionary<ToolType, ITool>
        {
            [ToolType.Pen] = penTool,
            [ToolType.Arrow] = arrowTool,
            [ToolType.Line] = arrowTool,
            [ToolType.Rect] = shapeTool,
            [ToolType.Ellipse] = shapeTool,
            [ToolType.Eraser] = eraserTool,
        };

        _pieMenu = new PieMenu
        {
            OnToolSelected = tool => Settings.CurrentTool = tool,
            OnColorSelected = color => Settings.CurrentColor = color,
        };
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _fadeEngine.Start();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _fadeEngine.Stop();
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!State.IsActive) return;
        Focus();
        var point = e.GetCurrentPoint(this);

        if (point.Properties.IsRightButtonPressed)
        {
            _pieMenu.Center = point.Position;
            _pieMenu.IsOpen = true;
            _pieMenu.UpdateMousePosition(point.Position);
            InvalidateVisual();
            e.Handled = true;
            return;
        }

        if (!point.Properties.IsLeftButtonPressed || _pieMenu.IsOpen) return;

        _currentStroke = new Stroke
        {
            Tool = Settings.CurrentTool,
            Color = Settings.CurrentColor,
            Width = Settings.CurrentWidth,
            FadeMode = Settings.FadeMode,
        };
        _tools[_currentStroke.Tool].OnPointerPressed(point.Position, _currentStroke);
        _drawingPointer = e.Pointer;
        _drawingPointer.Capture(this);
        if (_currentStroke.Tool != ToolType.Eraser)
            State.Strokes.Add(_currentStroke);
        InvalidateVisual();
        e.Handled = true;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);

        if (_pieMenu.IsOpen)
        {
            _pieMenu.UpdateMousePosition(e.GetCurrentPoint(this).Position);
            InvalidateVisual();
            e.Handled = true;
            return;
        }

        if (_currentStroke == null) return;

        _tools[_currentStroke.Tool].OnPointerMoved(e.GetCurrentPoint(this).Position, _currentStroke);
        InvalidateVisual();
        e.Handled = true;
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);

        if (_pieMenu.IsOpen && e.InitialPressMouseButton == MouseButton.Right)
        {
            _pieMenu.UpdateMousePosition(e.GetCurrentPoint(this).Position);
            _pieMenu.ConfirmSelection();
            _pieMenu.IsOpen = false;
            InvalidateVisual();
            e.Handled = true;
            return;
        }

        if (_currentStroke == null) return;

        _tools[_currentStroke.Tool].OnPointerReleased(e.GetCurrentPoint(this).Position, _currentStroke);
        FinishInput();
        e.Handled = true;
    }

    public void FinishInput()
    {
        if (_currentStroke != null) _currentStroke.IsComplete = true;
        _currentStroke = null;
        var pointer = _drawingPointer;
        _drawingPointer = null;
        if (pointer?.Captured == this) pointer.Capture(null);
        _pieMenu.IsOpen = false;
        InvalidateVisual();
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        FinishInput();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (!State.IsActive) return;

        var shortcut = OperatingSystem.IsMacOS() ? KeyModifiers.Meta : KeyModifiers.Control;
        if (e.Key == Key.Z && e.KeyModifiers.HasFlag(shortcut) && e.KeyModifiers.HasFlag(KeyModifiers.Shift))
        {
            State.ClearAll();
            InvalidateVisual();
            e.Handled = true;
            return;
        }

        if (e.Key == Key.Z && e.KeyModifiers.HasFlag(shortcut))
        {
            State.Undo();
            InvalidateVisual();
            e.Handled = true;
            return;
        }

        switch (e.Key)
        {
            case Key.D1: Settings.CurrentTool = ToolType.Pen; e.Handled = true; break;
            case Key.D2: Settings.CurrentTool = ToolType.Arrow; e.Handled = true; break;
            case Key.D3: Settings.CurrentTool = ToolType.Rect; e.Handled = true; break;
            case Key.D4: Settings.CurrentTool = ToolType.Ellipse; e.Handled = true; break;
            case Key.D5: Settings.CurrentTool = ToolType.Eraser; e.Handled = true; break;
        }

        var colors = new Dictionary<Key, Color>
        {
            [Key.Q] = Color.Parse("#FF4444"),
            [Key.W] = Color.Parse("#4488FF"),
            [Key.E] = Color.Parse("#44BB44"),
            [Key.R] = Color.Parse("#FFBB33"),
            [Key.T] = Colors.White,
        };
        if (colors.TryGetValue(e.Key, out var color))
        {
            Settings.CurrentColor = color;
            e.Handled = true;
        }
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        var delta = e.Delta.Y > 0 ? 1.0 : -1.0;
        Settings.CurrentWidth = Math.Clamp(Settings.CurrentWidth + delta, 1.0, 20.0);
        e.Handled = true;
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        context.DrawRectangle(new SolidColorBrush(Color.FromArgb(1, 0, 0, 0)), null, new Rect(Bounds.Size));

        foreach (var stroke in State.Strokes)
        {
            if (stroke.Points.Count < 2) continue;
            _tools[stroke.Tool].Render(context, stroke);
        }

        _pieMenu.Render(context);
    }
}
