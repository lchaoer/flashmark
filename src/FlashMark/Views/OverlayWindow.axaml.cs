using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Platform;
using FlashMark.Models;

namespace FlashMark.Views;

public partial class OverlayWindow : Window
{
    internal event Action? ExitAnnotationRequested;

    public OverlayWindow()
    {
        InitializeComponent();
        Activated += (_, _) => Canvas.Focus();
    }

    internal void UseSettings(DrawingSettings settings)
    {
        Canvas.Settings = settings;
        settings.Changed += UpdateStatus;
    }

    private void UpdateStatus() => StatusBar.Update(Canvas.Settings.CurrentTool, Canvas.Settings.FadeMode);

    internal void ShowOn(Screen screen)
    {
        Canvas.State.IsActive = true;
        BorderGlow.IsGlowVisible = StatusBar.IsBarVisible = true;
        UpdateStatus();
        Position = screen.Bounds.Position;
        if (!IsVisible) Show();
        Width = screen.Bounds.Width / screen.Scaling;
        Height = screen.Bounds.Height / screen.Scaling;
        Position = screen.Bounds.Position;
    }

    internal void EndAnnotation()
    {
        Canvas.State.IsActive = false;
        Canvas.FinishInput();
        Hide();
    }

    protected override void OnKeyDown(KeyEventArgs args)
    {
        base.OnKeyDown(args);
        if (args.Key != Key.Escape || !Canvas.State.IsActive) return;
        args.Handled = true;
        ExitAnnotationRequested?.Invoke();
    }

    protected override void OnClosing(WindowClosingEventArgs args)
    {
        if (!args.IsProgrammatic && args.CloseReason == WindowCloseReason.WindowClosing && Canvas.State.IsActive)
        {
            args.Cancel = true;
            ExitAnnotationRequested?.Invoke();
        }
        base.OnClosing(args);
    }

    protected override void OnClosed(EventArgs args)
    {
        Canvas.Settings.Changed -= UpdateStatus;
        base.OnClosed(args);
    }
}
