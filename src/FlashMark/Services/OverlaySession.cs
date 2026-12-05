using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Platform;
using FlashMark.Models;
using FlashMark.Platform;
using FlashMark.Views;

namespace FlashMark.Services;

internal sealed class OverlaySession : IDisposable
{
    private readonly Window _host = new() { ShowInTaskbar = false, ShowActivated = false };
    private readonly Dictionary<Screen, OverlayWindow> _overlays = new();
    private readonly DrawingSettings _settings = new();
    private readonly IPlatformHelper _platform;
    private bool _active;
    private bool _disposed;
    public bool HasHotkey { get; }

    public OverlaySession(IPlatformHelper platform)
    {
        _platform = platform;
        HasHotkey = platform.RegisterToggle(_host, Toggle);
        _host.Screens.Changed += OnScreensChanged;
    }

    public void Toggle()
    {
        if (_disposed) return;
        _active = !_active;
        if (!_active)
        {
            foreach (var overlay in _overlays.Values) overlay.EndAnnotation();
            return;
        }
        SyncScreens();
        if (_host.Screens.Primary is { } primary && _overlays.TryGetValue(primary, out var first))
            first.Activate();
    }

    private void OnScreensChanged(object? sender, EventArgs args) => SyncScreens();

    private void SyncScreens()
    {
        var screens = _host.Screens.All;
        foreach (var screen in _overlays.Keys.Except(screens).ToArray())
        {
            _overlays[screen].Close();
            _overlays.Remove(screen);
        }
        if (!_active) return;
        foreach (var screen in screens)
        {
            if (screen.Bounds.Width <= 0 || screen.Bounds.Height <= 0 || screen.Scaling <= 0) continue;
            if (!_overlays.TryGetValue(screen, out var overlay))
            {
                overlay = new OverlayWindow();
                overlay.UseSettings(_settings);
                overlay.ExitAnnotationRequested += Toggle;
                _platform.ConfigureOverlay(overlay);
                _overlays.Add(screen, overlay);
            }
            overlay.ShowOn(screen);
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _host.Screens.Changed -= OnScreensChanged;
        _platform.Dispose();
        foreach (var overlay in _overlays.Values) overlay.Close();
        _overlays.Clear();
        _host.Close();
    }
}
