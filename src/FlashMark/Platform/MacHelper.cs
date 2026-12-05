using System;
using System.Runtime.InteropServices;
using Avalonia.Controls;
using Avalonia.Threading;

namespace FlashMark.Platform;

internal sealed class MacHelper : IPlatformHelper
{
    private const string Carbon = "/System/Library/Frameworks/Carbon.framework/Carbon";
    private const string ObjectiveC = "/usr/lib/libobjc.A.dylib";
    private const uint FlashMarkSignature = 0x464D726B;
    private const uint KeyboardEventClass = 0x6B657962;
    private const uint HotKeyPressed = 5;
    private const uint DirectObject = 0x2D2D2D2D;
    private const uint HotKeyIdType = 0x686B6964;
    private const uint ControlShift = (1 << 12) | (1 << 9);
    private const int EventNotHandled = -9874;
    private readonly EventCallback _callback;
    private IntPtr _handler;
    private IntPtr _hotkey;
    private Action? _toggle;

    public MacHelper() => _callback = OnHotkey;

    [StructLayout(LayoutKind.Sequential)]
    private readonly struct CarbonPair(uint first, uint second)
    {
        public readonly uint First = first;
        public readonly uint Second = second;
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int EventCallback(IntPtr next, IntPtr nativeEvent, IntPtr context);

    [DllImport(Carbon)] private static extern IntPtr GetApplicationEventTarget();
    [DllImport(Carbon)] private static extern int InstallEventHandler(IntPtr target, EventCallback callback,
        uint count, in CarbonPair spec, IntPtr context, out IntPtr handler);
    [DllImport(Carbon)] private static extern int RegisterEventHotKey(uint key, uint modifiers, CarbonPair id,
        IntPtr target, uint options, out IntPtr hotkey);
    [DllImport(Carbon)] private static extern int GetEventParameter(IntPtr nativeEvent, uint name, uint type,
        IntPtr actualType, nuint size, IntPtr actualSize, out CarbonPair id);
    [DllImport(Carbon)] private static extern int UnregisterEventHotKey(IntPtr hotkey);
    [DllImport(Carbon)] private static extern int RemoveEventHandler(IntPtr handler);
    [DllImport(ObjectiveC)] private static extern IntPtr sel_registerName(string name);
    [DllImport(ObjectiveC, EntryPoint = "objc_msgSend")]
    private static extern void SetWindowFlags(IntPtr window, IntPtr selector, nuint flags);
    [DllImport("/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics")]
    private static extern int CGWindowLevelForKey(int key);

    public bool RegisterToggle(Window host, Action toggle)
    {
        var target = GetApplicationEventTarget();
        var spec = new CarbonPair(KeyboardEventClass, HotKeyPressed);
        if (InstallEventHandler(target, _callback, 1, in spec, IntPtr.Zero, out _handler) != 0)
            return false;
        if (RegisterEventHotKey(0x02, ControlShift, new CarbonPair(FlashMarkSignature, 1), target, 1, out _hotkey) != 0)
        {
            Dispose();
            return false;
        }
        _toggle = toggle;
        return true;
    }

    private int OnHotkey(IntPtr next, IntPtr nativeEvent, IntPtr context)
    {
        if (GetEventParameter(nativeEvent, DirectObject, HotKeyIdType, IntPtr.Zero, 8, IntPtr.Zero, out var id) != 0
            || id.First != FlashMarkSignature || id.Second != 1 || _toggle is not { } toggle)
            return EventNotHandled;
        Dispatcher.UIThread.Post(toggle);
        return 0;
    }

    public void ConfigureOverlay(Window overlay)
    {
        const nuint canJoinAllSpaces = 1 << 0, ignoresCycle = 1 << 6, fullScreenAuxiliary = 1 << 8;
        const int statusWindowLevelKey = 9;
        if (overlay.TryGetPlatformHandle() is { HandleDescriptor: "NSWindow" } window)
        {
            SetWindowFlags(window.Handle, sel_registerName("setCollectionBehavior:"), canJoinAllSpaces | ignoresCycle | fullScreenAuxiliary);
            SetWindowFlags(window.Handle, sel_registerName("setLevel:"), (nuint)CGWindowLevelForKey(statusWindowLevelKey));
        }
    }

    public void Dispose()
    {
        if (_hotkey != IntPtr.Zero) UnregisterEventHotKey(_hotkey);
        if (_handler != IntPtr.Zero) RemoveEventHandler(_handler);
        _hotkey = _handler = IntPtr.Zero;
        _toggle = null;
    }
}
