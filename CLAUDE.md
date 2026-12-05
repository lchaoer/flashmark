# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

FlashMark — a lightweight screen annotation tool with auto-fading strokes. C# / .NET 10 / Avalonia UI 12, targeting Windows and macOS.

## Build & Run

```bash
dotnet build
dotnet run --project src/FlashMark

# Portable exe (no .NET required to run)
dotnet publish src/FlashMark -c Release -r win-x64 --self-contained true \
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:PublishTrimmed=true -p:TrimMode=partial -o publish
bash packaging/macos/package.sh osx-arm64
```

Kill before rebuild: `taskkill /f /im FlashMark.exe`

The Windows release check launches the packaged executable and verifies the global shortcut and overlay lifecycle.

## Architecture

```
OverlaySession → one transparent OverlayWindow per connected display, hidden when inactive
  ├── DrawCanvas — core drawing surface, owns AppState, routes input to Tools
  │     ├── Tool system: ITool → PenTool, ArrowTool, ShapeTool, EraserTool
  │     └── PieMenu — right-click radial menu for tool/color switching
  ├── BorderGlow — multi-layer gradient glow border (active indicator)
  └── StatusBar — current tool/mode display

App.axaml.cs — TrayIcon setup (SkiaSharp-generated icon), ShutdownMode.OnExplicitShutdown
AppState — per-canvas strokes and activation; DrawingSettings — shared tool, width and color
FadeEngine — DispatcherTimer at 60fps, handles opacity decay and stroke removal
WindowsHelper / MacHelper — native hotkey registration and window behavior
```

## Key Design Decisions

- **Hit-test on transparent window**: Panel must have `Background="#01000000"` (alpha=1) — fully transparent surfaces don't receive pointer events in Avalonia.
- **Lifetime**: Explicit shutdown and a never-shown host keep the tray and shortcut alive independently of the overlay windows.
- **Global hotkey**: Register Control+Shift+D once per process with Win32 RegisterHotKey or Carbon RegisterEventHotKey. The tray toggle remains available on conflict.
- **Display layout**: Position windows at each screen's origin; divide its reported bounds by its scaling for logical canvas size. Reconcile on screen changes, keeping surviving canvases intact.

## Code Conventions

- All code comments, strings, TODOs, and identifiers must be in English (no Chinese in code files).
- SkiaSharp is used only for tray icon generation, not for main drawing (which uses Avalonia's DrawingContext).
