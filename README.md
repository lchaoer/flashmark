<p align="center">
  <img src="assets/icon.png" alt="FlashMark" width="80" />
</p>

<h1 align="center">FlashMark</h1>

<p align="center">
  <strong>Draw. Fade. Focus.</strong><br/>
  A lightweight screen annotation tool with auto-fading strokes.<br/>
  Built for remote meetings, teaching, and screen sharing.
</p>

<p align="center">
  <img src="assets/demo.gif" alt="FlashMark Demo" width="720" />
</p>

---

## Quick Start

1. **Download** from [Releases](https://github.com/lchaoer/flashmark/releases): `FlashMark.exe` for Windows x64, `FlashMark-osx-arm64.zip` for Apple silicon, or `FlashMark-osx-x64.zip` for Intel Macs. No .NET installation is needed.
2. **Launch** the executable on Windows, or unzip and open `FlashMark.app` on macOS. Look for the icon in the system tray or menu bar.
3. **Annotate** — press **Control+Shift+D** on either platform. Draw on any connected display; press the shortcut again to return control to the desktop. The tray/menu-bar toggle also works if the shortcut is already taken.

The Windows executable is unsigned. The Mac app is ad-hoc signed, not Developer ID signed or notarized. Verify your download against the release checksums. For a trusted download blocked by Gatekeeper, see [Apple's per-app approval instructions](https://support.apple.com/102445).

## Use Cases

| Scenario | How FlashMark helps |
|----------|-------------------|
| **Remote meetings** | Circle key data points, draw arrows to guide attention — strokes fade so your screen stays clean |
| **Teaching & demos** | Annotate live code, diagrams, or slides without switching apps |
| **Code reviews** | Highlight lines, draw connections between components during screen share |
| **Presentations** | Emphasize slides in real-time, annotations disappear before the next topic |
| **Bug reports** | Quickly mark UI issues on screen while walking through reproduction steps |

## Why FlashMark?

Most annotation tools are designed for **screenshots** — you take a snapshot, mark it up, save it. FlashMark is designed for **live screen** — you draw directly on your desktop in real-time.

| | Traditional tools | FlashMark |
|---|---|---|
| **Workflow** | Screenshot → annotate → share | Draw directly on screen |
| **Persistence** | Annotations stay forever | Auto-fade after 3 seconds |
| **Switching** | Open app, select area, draw | One hotkey, draw anywhere |
| **Screen clutter** | Builds up over time | Always clean |
| **During meetings** | Awkward alt-tab to tool | Instant overlay, zero disruption |

## How It Works

```mermaid
stateDiagram-v2
    [*] --> Idle: Launch
    Idle --> Annotating: Ctrl+Shift+D
    Annotating --> Idle: Ctrl+Shift+D

    state Idle {
        [*] --> Background
        Background: Hidden in system tray, zero interference
    }

    state Annotating {
        [*] --> Draw
        Draw: Fullscreen overlay with blue glow border
        Draw: Left click to draw, strokes auto-fade
        Draw: Right click for pie menu
    }
```

## Features

| Feature | Description |
|---------|-------------|
| **Auto-fading** | Strokes fade away automatically (2s delay + 1s fade) |
| **5 Tools** | Pen, Arrow, Rectangle, Ellipse, Eraser |
| **5 Colors** | Red, Blue, Green, Yellow (default), White |
| **Pie Menu** | Right-click radial menu for quick tool/color switching |
| **Global Hotkey** | `Ctrl+Shift+D` toggles annotation mode from anywhere |
| **Multiple displays** | One canvas per extended display, including displays attached while drawing. Tool, color and width are shared; strokes and undo stay on the display where you draw. Start a new stroke when moving to another display. |
| **Visual Feedback** | Blue gradient glow border + status bar when active |
| **System Tray / Menu Bar** | Toggle or exit without a hotkey |
| **Undo / Clear** | Undo or clear strokes on the focused display |
| **Stroke Width** | Scroll wheel to adjust (1px ~ 20px, default 5px) |
| **Stealth Mode** | Hidden from Alt+Tab, invisible when inactive |

## Keyboard Shortcuts

> Only work in annotation mode (after `Ctrl+Shift+D`)

| Shortcut | Action |
|----------|--------|
| `Ctrl+Shift+D` | Toggle annotation mode (**global**) |
| `Esc` | Exit annotation mode on all displays |
| `Right Click` | Open Pie Menu |
| `Scroll Wheel` | Adjust stroke width |
| `Ctrl+Z` / `Ctrl+Shift+Z` (Windows), `Cmd+Z` / `Cmd+Shift+Z` (macOS) | Undo / clear the focused canvas |
| `1` `2` `3` `4` `5` | Pen / Arrow / Rect / Ellipse / Eraser |
| `Q` `W` `E` `R` `T` | Red / Blue / Green / Yellow / White |

## Tech Stack

- C# / .NET 10
- Avalonia UI 12
- Skia-based 2D rendering
- Win32 / macOS native shortcut registration and overlay window behavior

## Build from Source

```bash
# Run in development
dotnet build
dotnet run --project src/FlashMark

# Build portable exe (no .NET required to run)
dotnet publish src/FlashMark -c Release -r win-x64 --self-contained true \
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true \
  -p:PublishTrimmed=true -p:TrimMode=partial -o publish

# Build the macOS app bundle and zip on a Mac (use osx-x64 for Intel)
bash packaging/macos/package.sh osx-arm64
```

## Roadmap

- [x] P0 — Windows annotation with auto-fade
- [x] Multi-display annotation on Windows and macOS
- [ ] P1 — Number markers ①②③, magnifier, fade/permanent toggle
- [ ] P2 — Text annotations, spotlight, custom hotkeys

## License

MIT
