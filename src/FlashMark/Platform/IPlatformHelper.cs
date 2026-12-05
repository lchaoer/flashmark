using System;
using Avalonia.Controls;

namespace FlashMark.Platform;

internal interface IPlatformHelper : IDisposable
{
    bool RegisterToggle(Window host, Action toggle);
    void ConfigureOverlay(Window overlay);
}
