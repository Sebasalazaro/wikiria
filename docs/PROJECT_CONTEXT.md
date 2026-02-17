# Wikiria Project Context Guide

> **Purpose:** This document helps AI assistants understand the project structure, objectives, requirements, and current state.

---

## Project Overview

**Name:** Wikiria  
**Type:** Desktop Overlay Application (WPF + WebView2)  
**Target:** Windows 10/11 (64-bit)  
**Language:** C# / .NET 8.0  
**Purpose:** In-game wiki overlay for Terraria with global hotkey

### Core Concept
Players can press `Ctrl+Shift+W` while playing Terraria to instantly bring up a transparent overlay showing the Terraria wiki (terraria.wiki.gg), search for items/NPCs/guides, then hide it with the same hotkey—without alt-tabbing or breaking immersion.

---

## Project Objectives

### Primary Goals
1. **Non-intrusive overlay** - Transparent window that stays on top
2. **Global hotkey** - Works even when Terraria is focused (Ctrl+Shift+W)
3. **Fast & lightweight** - <150MB RAM, <1% CPU, <2s startup
4. **Secure** - No game memory access, no anti-cheat issues
5. **User-friendly** - Simple, intuitive, requires no configuration

### Secondary Goals
- System tray integration (minimize to tray)
- Remember window size/position
- Smooth animations (fade in/out)
- Settings for customization (hotkey, opacity)
- First-run tutorial/welcome

---

## Technical Architecture

### Tech Stack
- **UI Framework:** WPF (Windows Presentation Foundation)
- **Browser Engine:** WebView2 (Chromium-based)
- **Language:** C# 12 / .NET 8.0
- **Target Wiki:** https://terraria.wiki.gg
- **Global Hotkey:** Win32 API (RegisterHotKey)

### Project Structure
```
Wikiria/
├── App.xaml / App.xaml.cs          # Application entry point
├── MainWindow.xaml / .xaml.cs      # Main overlay window
├── Models/
│   └── AppConfig.cs                # Configuration data model
├── Services/
│   ├── ConfigManager.cs            # JSON config persistence
│   └── GlobalHotkeyManager.cs      # Win32 hotkey registration
├── Helpers/
│   └── SecurityValidator.cs        # Input validation & sanitization
├── Assets/                         # Icons and resources
└── docs/
    ├── TODO.md                     # Current tasks
    ├── PROJECT_CONTEXT.md          # This file
    └── SECURITY.md                 # Security specification
```

### Key Components

#### 1. App.xaml.cs (Application Entry)
- Global exception handling
- DLL hijacking prevention (`SetDllDirectory("")`)
- Creates MainWindow on startup
- Future: NotifyIcon for system tray

#### 2. MainWindow.xaml (UI)
- Transparent borderless window
- Custom title bar (draggable)
- Search bar (auto-focus on open)
- Navigation buttons (back/forward/home/refresh)
- WebView2 container

#### 3. MainWindow.xaml.cs (Logic)
- WebView2 initialization
- Security restrictions (domain whitelist, block downloads/popups)
- Event handlers (button clicks, keyboard shortcuts)
- Search functionality

#### 4. GlobalHotkeyManager (Hotkey System)
- Wraps Win32 RegisterHotKey API
- Listens for WM_HOTKEY messages
- Fires HotkeyPressed event
- **Status:** Implemented but not integrated yet

#### 5. ConfigManager (Settings)
- Loads/saves JSON to `%APPDATA%\Wikiria\config.json`
- Provides AppConfig with validated values
- Handles defaults and corrupt files

---

## UI/UX Design

### Visual Theme
**Terraria-Inspired Dark Mode:**
- Background: `#1a1a1a` (95% opacity)
- Accents: Copper `#cd7f32` and Gold `#ffd700`
- Text: Light gray `#e0e0e0`
- Rounded corners (8px) with drop shadow

### Window Behavior
- **Topmost:** Always stays above Terraria
- **Transparent:** See-through background (not click-through when visible)
- **Draggable:** Click title bar to move
- **Resizable:** Min 400x300, default 800x600
- **No taskbar entry:** Hidden from taskbar when minimized

### Keyboard Shortcuts
- `Ctrl+Shift+W` - Toggle show/hide overlay
- `ESC` - Close overlay
- `Ctrl+F` - Focus search bar
- `Ctrl+K` - Clear search
- `Enter` (in search) - Search wiki

---

## Security Model

### Principles
1. **Least Privilege:** Run as normal user, no admin required
2. **Process Isolation:** No interaction with Terraria's process
3. **Input Validation:** All user input sanitized and bounds-checked
4. **Defense in Depth:** Multiple layers of security controls

### Implemented Security Measures
- DLL hijacking prevention
- Config validation with automatic sanitization
- WebView2 domain whitelist (only terraria.wiki.gg)
- Downloads blocked
- Popups blocked
- Permissions denied (camera, mic, location)
- Error messages sanitized (no path disclosure)
- DevTools disabled in Release builds
- No credentials stored (local app only)

### What We DON'T Do
- Read Terraria's memory
- Inject DLLs into Terraria
- Hook Terraria's functions
- Request admin privileges
- Use %ProgramFiles% or system folders

**Security Docs:** See [SECURITY.md](SECURITY.md) for comprehensive details

---

## Configuration & Storage

### User Data Location
- **Config:** `%APPDATA%\Wikiria\config.json`
- **WebView2 Cache:** `%APPDATA%\Wikiria\WebView2Cache\`
- **Logs (future):** `%APPDATA%\Wikiria\logs\`

### AppConfig Structure
```csharp
{
  "Window": {
    "Width": 800,
    "Height": 600,
    "Left": NaN,  // NaN = center screen
    "Top": NaN,
    "RememberPosition": true
  },
  "GlobalHotkey": "Ctrl+Shift+W",
  "Opacity": 0.95,
  "Theme": "Dark",
  "StartWithWindows": false,
  "MinimizeToTray": true,
  "DefaultWikiUrl": "https://terraria.wiki.gg",
  "EnableCache": true,
  "ZoomLevel": 100,
  "EnableDevTools": false  // Release: false, Debug: true
}
```

All properties have validation to prevent crashes from user tampering.

---

## Development Status

### Phase 0: Project Setup [COMPLETE]
- Project structure created
- All dependencies added
- Basic UI implemented
- WebView2 integrated
- Security hardened
- Builds successfully

### Phase 1: Core Features [70% COMPLETE]
**Done:**
- Transparent overlay window
- WebView2 with navigation
- Search functionality
- Keyboard shortcuts (ESC, Ctrl+F, Ctrl+K)
- Security restrictions

**In Progress:**
- Global hotkey integration (code exists, needs connection)
- System tray icon
- Window state persistence

**Not Started:**
- Fade animations
- First-run experience
- Settings window

### Phase 2+: Future Features
- Enhanced WebView (CSS injection, bookmarks)
- Quality of life (auto-hide, search history)
- Installer and distribution
- Auto-update mechanism

---

## Development Commands

### Build & Run
```powershell
# Build debug
dotnet build

# Build release
dotnet build -c Release

# Run
dotnet run

# Publish single-file
dotnet publish -c Release -r win-x64 --self-contained false /p:PublishSingleFile=true
```

### Testing
```powershell
# Check vulnerabilities
dotnet list package --vulnerable

# Check outdated
dotnet list package --outdated

# Test with Terraria
# 1. Open Terraria in windowed/borderless
# 2. Run Wikiria
# 3. Test hotkey from in-game
```

---

## User Requirements

### Developer (Sebastian) Background
- Web pentester learning thick client security
- Wants secure, production-ready code
- Interested in learning desktop app architecture
- Plans to publish open-source

### End User (Terraria Players) Needs
- Quick access to wiki without alt-tabbing
- Minimal performance impact
- Easy to use (no complex setup)
- Safe to use (no anti-cheat issues)
- Lightweight and unobtrusive

---

## Dependencies

### NuGet Packages (All Locked Versions)
```xml
Microsoft.Web.WebView2          v1.0.2210.55   (Microsoft-signed)
PInvoke.User32                  v0.7.124       (Win32 API wrapper)
PInvoke.Kernel32                v0.7.124       (Win32 API wrapper)
Newtonsoft.Json                 v13.0.3        (JSON serialization)
System.Drawing.Common           v8.0.0         (Icons, tray)
```

All dependencies justified and audited. No unnecessary packages.

---

## Testing Strategy

### Manual Testing Checklist
1. **Build Test:** Clean build with no errors
2. **Launch Test:** App starts in <2 seconds
3. **WebView Test:** Wiki loads correctly
4. **Navigation Test:** Back/forward/home buttons work
5. **Search Test:** Enter query → navigates to results
6. **Hotkey Test:** Ctrl+Shift+W toggles visibility
7. **Security Test:**
   - Try visiting google.com → Blocked
   - Try downloading file → Blocked
   - Verify no admin privileges required
8. **Terraria Integration Test:**
   - Run Terraria (windowed)
   - Press hotkey from game → Overlay appears
   - Verify no FPS drop

### Performance Targets
- **Startup:** < 2 seconds
- **Memory:** < 150MB RAM
- **CPU:** < 1% when idle
- **FPS Impact:** None measurable

---

## Code Style & Conventions

### Naming
- PascalCase: Classes, Properties, Methods
- camelCase: Private fields (with `_` prefix)
- UPPER_CASE: Constants

### Comments
- XML doc comments for public APIs
- Inline comments for complex logic
- Security-related code marked with `// SECURITY:`

### Error Handling
- Try-catch around I/O operations
- User-facing: Generic messages
- Internal: Detailed logging (sanitized)
- Never expose internal paths or stack traces

---

## Key Learning Points

### Desktop vs Web Security
- Desktop apps run with user's privileges
- No credentials to protect in local apps
- DLL hijacking is main threat (not XSS/SQLi)
- Admin privileges make apps LESS secure
- Process isolation from games is critical

### WPF Architecture
- XAML defines UI, C# defines logic
- Event-driven programming model
- Async/await for non-blocking operations
- MVVM pattern (not yet implemented, keep simple for now)

### Windows APIs
- RegisterHotKey for global hotkeys
- SetDllDirectory for DLL security
- NotifyIcon for system tray
- Win32 interop via P/Invoke

---

## Current Session Goal

**Implement Global Hotkey Integration:**
1. Wire up GlobalHotkeyManager in App.xaml.cs
2. Connect HotkeyPressed event to MainWindow toggle
3. Test hotkey works while Terraria focused
4. Handle edge cases (hotkey already registered)

**After that:**
- System tray integration
- Window state persistence
- Smooth animations

---

## Project Contacts

**Developer:** Sebastian (Web pentester → Desktop developer)  
**Repository:** [Will be on GitHub]  
**License:** MIT  
**Target Release:** Public open-source

---

## Success Criteria

### MVP (Minimum Viable Product)
- [x] Overlay window displays
- [x] WebView2 loads wiki
- [ ] Global hotkey works
- [ ] System tray integration
- [ ] Window persistence
- [x] Security hardened

### v1.0 Goals
- All MVP features complete
- Smooth animations
- Settings window
- First-run tutorial
- Code signed
- Installer

### v2.0 Ideas
- Multiple wiki support
- Bookmarks/favorites
- Search history
- Screenshot integration
- Community features

---

**Last Updated:** February 16, 2026  
**Status:** Sprint 2 - Core Features Implementation  
**Next Focus:** Global Hotkey Integration

---

_This document is the source of truth for AI assistants working on Wikiria. Keep it updated as the project evolves._
