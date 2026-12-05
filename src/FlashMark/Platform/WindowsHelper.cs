using System;
using System.Runtime.InteropServices;
using Avalonia.Controls;
using Avalonia.Threading;

namespace FlashMark.Platform;

internal sealed class WindowsHelper : IPlatformHelper
{
    private const int ToggleId = 1;
    private const uint WmHotkey = 0x0312;
    private const uint ControlShiftNoRepeat = 0x0002 | 0x0004 | 0x4000;
    private Window? _host;
    private IntPtr _handle;
    private Action? _toggle;

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr handle, int id, uint modifiers, uint key);

    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr handle, int id);

    public bool RegisterToggle(Window host, Action toggle)
    {
        var handle = host.TryGetPlatformHandle()?.Handle ?? IntPtr.Zero;
        if (handle == IntPtr.Zero || !RegisterHotKey(handle, ToggleId, ControlShiftNoRepeat, 0x44))
            return false;

        _host = host;
        _handle = handle;
        _toggle = toggle;
        Win32Properties.AddWndProcHookCallback(host, OnMessage);
        return true;
    }

    private IntPtr OnMessage(IntPtr handle, uint message, IntPtr parameter, IntPtr data, ref bool handled)
    {
        if (message == WmHotkey && parameter == ToggleId && _toggle is { } toggle)
        {
            handled = true;
            Dispatcher.UIThread.Post(toggle);
        }
        return IntPtr.Zero;
    }

    public void ConfigureOverlay(Window overlay) =>
        Win32Properties.AddWindowStylesCallback(overlay, (style, extended) =>
            (style, (extended | 0x00000080u) & ~0x00040000u));

    public void Dispose()
    {
        if (_host == null) return;
        UnregisterHotKey(_handle, ToggleId);
        Win32Properties.RemoveWndProcHookCallback(_host, OnMessage);
        _host = null;
        _toggle = null;
    }
}
