# Wikiria TODO List

**Last Updated:** February 16, 2026  
**Current Sprint:** Sprint 2 - Core Overlay Features  
**Status:** Phase 0 Complete | Phase 1 In Progress (70%)

---

## Current Sprint Goals

### HIGH PRIORITY

#### 1. Implement Global Hotkey Integration [NEXT UP]
- [ ] Integrate GlobalHotkeyManager with App.xaml.cs
- [ ] Connect HotkeyPressed event to MainWindow show/hide
- [ ] Test hotkey registration on app startup
- [ ] Handle hotkey conflicts gracefully (show error message)
- [ ] Verify hotkey works while Terraria is focused
- [ ] Test in windowed and borderless window modes

**Files:** `Services/GlobalHotkeyManager.cs`, `App.xaml.cs`, `MainWindow.xaml.cs`

#### 2. System Tray Integration
- [ ] Add NotifyIcon to App.xaml.cs
- [ ] Create or find simple tray icon (16x16)
- [ ] Context menu: Show/Hide, Settings, Exit
- [ ] Double-click tray icon to toggle overlay
- [ ] Minimize to tray (not taskbar)
- [ ] Show tooltip with current hotkey

**Files:** `App.xaml.cs` (add NotifyIcon)

#### 3. Window State Persistence
- [ ] Load window size/position from config on startup
- [ ] Save window size/position on close
- [ ] Handle multi-monitor scenarios (window off-screen)
- [ ] Persist last opened wiki page URL (optional)

**Files:** `MainWindow.xaml.cs`, use `ConfigManager`

---

## MEDIUM PRIORITY

#### 4. Smooth Animations
- [ ] Fade in animation when showing (200ms)
- [ ] Fade out animation when hiding (200ms)
- [ ] Use WPF Storyboard with DoubleAnimation on Opacity

**Files:** `MainWindow.xaml.cs`

#### 5. First-Run Experience
- [ ] Detect first run (add `IsFirstRun` to AppConfig)
- [ ] Show welcome message with instructions
- [ ] Explain hotkey usage: "Press Ctrl+Shift+W to show/hide"
- [ ] Offer to change hotkey if desired

**Files:** `App.xaml.cs`, `Models/AppConfig.cs`

#### 6. Settings Window
- [ ] Create SettingsWindow.xaml
- [ ] Hotkey configuration UI
- [ ] Opacity slider (50%-100%)
- [ ] Theme selection (keep as Dark for now)
- [ ] Start with Windows toggle
- [ ] Apply button saves to config

**Files:** New `Views/SettingsWindow.xaml`, `Views/SettingsWindow.xaml.cs`

---

## LOW PRIORITY

#### 7. Application Icon
- [ ] Design or find Terraria-themed icon
- [ ] Create icon.ico (16x16, 32x32, 48x48, 256x256)
- [ ] Uncomment ApplicationIcon line in .csproj
- [ ] Use same icon for NotifyIcon

#### 8. Performance Testing
- [ ] Profile startup time (target < 2 seconds)
- [ ] Monitor memory usage (target < 150MB)
- [ ] Test with Terraria running (measure FPS impact)
- [ ] Verify CPU usage < 1% when idle

#### 9. Error Logging
- [ ] Create Logger class
- [ ] Write logs to %APPDATA%\Wikiria\logs\
- [ ] Implement log rotation (keep last 7 days)
- [ ] Log startup, shutdown, hotkey events, errors

---

## COMPLETED

### Phase 0: Project Setup
- [x] Created project structure
- [x] Initialized .NET 8 WPF project
- [x] Added all NuGet packages
- [x] Set up App.xaml with Terraria theme
- [x] Created MainWindow with transparent UI
- [x] Implemented WebView2 integration
- [x] Basic navigation (back/forward/home/refresh)
- [x] Search bar with Enter to search
- [x] Keyboard shortcuts (ESC, Ctrl+F, Ctrl+K)
- [x] Configuration system (AppConfig + ConfigManager)
- [x] Created GlobalHotkeyManager stub
- [x] App builds and runs successfully

### Security Implementation
- [x] DLL hijacking prevention
- [x] Input validation (SecurityValidator)
- [x] Config bounds checking
- [x] WebView2 security hardening
- [x] Error message sanitization
- [x] Least privilege execution (no admin)
- [x] Process isolation from Terraria

---

## Upcoming Phases

### Phase 3: Enhanced WebView Features
- [ ] CSS injection for better dark theme
- [ ] Zoom controls (Ctrl+/- working)
- [ ] Bookmark favorite pages
- [ ] Recent pages history

### Phase 4: Quality of Life
- [ ] Auto-hide after inactivity
- [ ] Remember last scroll position per page
- [ ] Quick search from anywhere (inline)
- [ ] Multiple wiki support (Minecraft, etc.)

### Phase 5: Distribution
- [ ] Create installer (WiX or Inno Setup)
- [ ] Code signing
- [ ] Auto-update mechanism
- [ ] GitHub releases with checksums

---

## Testing Checklist

- [ ] Hotkey works from Terraria (windowed)
- [ ] Hotkey works from Terraria (borderless)
- [ ] Window stays on top of game
- [ ] No FPS drop in game (<1% CPU)
- [ ] Tray icon works correctly
- [ ] Double-click tray shows/hides
- [ ] Window position persists
- [ ] Multi-monitor support works
- [ ] Config validation prevents crashes

---

## Notes

**Current Working Features:**
- Transparent overlay window with Terraria-themed UI
- WebView2 loads wiki perfectly
- Navigation and search work
- Security hardened (navigation restricted, downloads blocked)
- Proper error handling

**Known Issues:**
- Hotkey exists but not connected to window
- No tray icon yet
- Window position not saved
- No animations

**Next Session Focus:** Implement hotkey integration → System tray → Window persistence

---

**Version:** 1.0.0-alpha  
**Build:** Debug & Release both working  
**Security:** Hardened and documented
