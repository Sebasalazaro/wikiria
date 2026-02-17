# Wikiria - Terraria Wiki Overlay App
## Project Roadmap & Development Plan

**Tech Stack:** C# WPF + WebView2 + .NET 8.0  
**Target Platform:** Windows 10/11 (x64)  
**Primary Goal:** In-game wiki overlay with global hotkey, secure, performant, non-intrusive

---

## 📋 Phase 0: Project Setup & Foundation
- [x] Create project structure
- [ ] Initialize .NET 8 WPF project
- [ ] Add WebView2 NuGet package (Microsoft.Web.WebView2)
- [ ] Add Windows API helpers NuGet (PInvoke.User32)
- [ ] Create .gitignore for .NET projects
- [ ] Set up App.xaml and MainWindow.xaml
- [ ] Configure app icon and metadata
- [ ] Create README.md with setup instructions

---

## 📋 Phase 1: Basic Window Infrastructure
### 1.1 Main Window Setup
- [ ] Create transparent borderless window
- [ ] Set window to topmost (WS_EX_TOPMOST)
- [ ] Implement click-through when inactive (WS_EX_TRANSPARENT)
- [ ] Add rounded corners with drop shadow
- [ ] Set initial size (800x600) and center on screen
- [ ] Implement window drag functionality (via title bar)
- [ ] Add minimize to system tray
- [ ] Save/restore window position on close/open

### 1.2 Window State Management
- [ ] Create WindowStateManager class
- [ ] Implement Show/Hide toggle logic
- [ ] Add smooth fade in/out animations (200ms)
- [ ] Persist window size and position to config file
- [ ] Handle multiple monitor setups correctly
- [ ] Ensure window stays within screen bounds

---

## 📋 Phase 2: Global Hotkey System
### 2.1 Hotkey Registration
- [ ] Create GlobalHotkey class wrapper
- [ ] Implement RegisterHotKey Win32 API
- [ ] Default hotkey: Ctrl+Shift+W (configurable)
- [ ] Add HwndSource hook for WM_HOTKEY messages
- [ ] Proper cleanup: UnregisterHotKey on exit
- [ ] Handle hotkey conflicts gracefully
- [ ] Show notification if hotkey registration fails

### 2.2 Hotkey Configuration
- [ ] Create settings UI for custom hotkey
- [ ] Hotkey recorder control (press any combination)
- [ ] Validate hotkey combinations (avoid system keys)
- [ ] Save hotkey preference to config
- [ ] Display current hotkey in system tray tooltip

---

## 📋 Phase 3: WebView2 Integration
### 3.1 Basic WebView Setup
- [ ] Add WebView2 control to MainWindow.xaml
- [ ] Initialize WebView2 with custom user data folder
- [ ] Set up CoreWebView2InitializationCompleted event
- [ ] Load Terraria wiki URL (https://terraria.wiki.gg)
- [ ] Handle initialization errors gracefully
- [ ] Add loading spinner during initialization

### 3.2 Navigation & Security
- [ ] Restrict navigation to terraria.wiki.gg domain only
- [ ] Block pop-ups and new window requests
- [ ] Disable file downloads in WebView2
- [ ] Set custom User-Agent: "Wikiria/1.0"
- [ ] Enable HTTPS-only mode
- [ ] Inject custom CSS for dark theme consistency
- [ ] Handle navigation errors (offline, SSL issues)

### 3.3 WebView Performance
- [ ] Set memory limits for WebView2 process
- [ ] Enable GPU acceleration
- [ ] Configure cache strategy (persistent cache)
- [ ] Lazy-load WebView2 (initialize on first show)
- [ ] Preload on app start in background (optional)

---

## 📋 Phase 4: Search & UI Features
### 4.1 Search Interface
- [ ] Create custom search bar overlay (on top of WebView)
- [ ] Auto-focus search bar when overlay opens
- [ ] Implement search suggestions/autocomplete
- [ ] Navigate to wiki search results
- [ ] Add search history (last 10 searches)
- [ ] Clear search history button
- [ ] Keyboard shortcuts: Ctrl+F focus search, Ctrl+K clear

### 4.2 UI Polish
- [ ] Design dark theme UI (#1a1a1a background, 85% opacity)
- [ ] Custom title bar with minimize, settings, close buttons
- [ ] Add Terraria-themed styling (copper/gold accents)
- [ ] Smooth animations for show/hide transitions
- [ ] Loading indicator during page load
- [ ] Toast notifications for actions (hotkey changed, etc.)
- [ ] Responsive layout for different window sizes

### 4.3 Navigation Controls
- [ ] Back/Forward buttons for wiki browsing
- [ ] Refresh button
- [ ] Home button (return to main wiki page)
- [ ] Zoom controls (Ctrl+/-, Ctrl+0 reset)
- [ ] Bookmark favorite pages (star icon)
- [ ] Recent pages list (sidebar or dropdown)

---

## 📋 Phase 5: Configuration & Settings
### 5.1 Settings Panel
- [ ] Create Settings window/panel
- [ ] Hotkey customization
- [ ] Opacity slider (70%-100%)
- [ ] Default wiki URL (allow different wikis)
- [ ] Start with Windows option
- [ ] Auto-hide after inactivity timeout
- [ ] Theme selection (dark/light/auto)
- [ ] Font size adjustment

### 5.2 Configuration Persistence
- [ ] Create ConfigManager class
- [ ] Use JSON for config file (appsettings.json)
- [ ] Store in %APPDATA%/Wikiria/
- [ ] Validate config on load
- [ ] Provide default config fallback
- [ ] Export/Import config feature

---

## 📋 Phase 6: System Tray Integration
### 6.1 Tray Icon
- [ ] Create NotifyIcon with custom icon
- [ ] Context menu: Show, Settings, Exit
- [ ] Double-click to toggle overlay
- [ ] Show current hotkey in tooltip
- [ ] Notification on app start (optional)
- [ ] Balloon tip for important messages

### 6.2 Tray Behavior
- [ ] Close button minimizes to tray (not exit)
- [ ] Right-click menu: Show/Hide, Settings, About, Exit
- [ ] Option to "actually exit" vs minimize
- [ ] Animate icon on hotkey press (optional)

---

## 📋 Phase 7: Game Safety & Compatibility
### 7.1 Non-Intrusive Design
- [ ] Verify no memory reading from Terraria process
- [ ] Verify no DLL injection or hooking
- [ ] Use only standard Windows APIs
- [ ] Test with Terraria windowed & fullscreen
- [ ] Ensure overlay works in borderless window mode
- [ ] Handle game resolution changes gracefully

### 7.2 Performance Testing
- [ ] Monitor CPU usage (should be <1% idle)
- [ ] Monitor memory usage (target <150MB)
- [ ] Test WebView2 process impact
- [ ] Profile frame time impact on Terraria
- [ ] Test with low-end hardware (integrated GPU)
- [ ] Optimize startup time (<2 seconds)

---

## 📋 Phase 8: Polish & Error Handling
### 8.1 Error Handling
- [ ] Create global exception handler
- [ ] Log errors to file (%APPDATA%/Wikiria/logs/)
- [ ] Graceful degradation if WebView2 not installed
- [ ] Show helpful error messages to user
- [ ] Auto-recovery from crashes (save state)
- [ ] Telemetry opt-in for crash reports (optional)

### 8.2 User Experience
- [ ] First-run tutorial/tooltip
- [ ] Keyboard shortcut cheat sheet (F1 or ?)
- [ ] About dialog with version info
- [ ] Check for updates feature (GitHub releases)
- [ ] Onboarding: explain hotkey and usage
- [ ] Smooth animations throughout

---

## 📋 Phase 9: Testing & QA
### 9.1 Functional Testing
- [ ] Test all hotkey combinations
- [ ] Test window states (minimize, maximize, restore)
- [ ] Test multi-monitor scenarios
- [ ] Test navigation restrictions (security)
- [ ] Test with no internet connection
- [ ] Test with WebView2 Runtime missing
- [ ] Test on fresh Windows install

### 9.2 Integration Testing
- [ ] Test with Terraria running (windowed)
- [ ] Test with Terraria (fullscreen borderless)
- [ ] Test with Terraria (exclusive fullscreen)
- [ ] Test with other overlays (Discord, Steam)
- [ ] Test during game transitions (menu to game)
- [ ] Verify no game performance impact

### 9.3 Performance Testing
- [ ] Memory leak testing (24hr run)
- [ ] CPU usage monitoring
- [ ] WebView2 memory limits working
- [ ] Hotkey response time (<50ms)
- [ ] Window show/hide speed (<200ms)
- [ ] Page load times with cache

---

## 📋 Phase 10: Documentation & Distribution
### 10.1 Documentation
- [ ] Complete README.md with features
- [ ] Installation instructions
- [ ] Troubleshooting guide
- [ ] FAQ section
- [ ] Screenshots and demo GIF
- [ ] Developer documentation for contributors

### 10.2 Build & Release
- [ ] Configure Release build (optimized)
- [ ] Create installer (WiX Toolset or Inno Setup)
- [ ] Include WebView2 Runtime bootstrapper
- [ ] Code signing certificate (optional but recommended)
- [ ] Create GitHub release with changelog
- [ ] Publish to Microsoft Store (optional)
- [ ] Auto-update mechanism

---

## 📋 Phase 11: Future Enhancements (v2.0+)
- [ ] Offline mode with cached pages
- [ ] Multiple wiki support (Minecraft, Stardew, etc.)
- [ ] Custom notes/annotations per wiki page
- [ ] Wiki page bookmarks and collections
- [ ] Screenshot capture and annotation
- [ ] Item/NPC quick lookup (parse game screen?)
- [ ] Integration with Terraria mod APIs
- [ ] Browser extension alternative
- [ ] Mobile companion app
- [ ] Community wiki contributions

---

## 🎯 Current Sprint Focus
**Sprint 1 (Current):** Phase 0-1 - Project setup and basic window infrastructure  
**Sprint 2:** Phase 2-3 - Hotkey system and WebView2 integration  
**Sprint 3:** Phase 4-5 - Search features and configuration  
**Sprint 4:** Phase 6-8 - Polish, tray, error handling  
**Sprint 5:** Phase 9-10 - Testing and release

---

## 📝 Development Notes
- Use MVVM pattern for clean separation of concerns
- Async/await for all I/O and initialization
- Dispose pattern for Win32 resources (hotkeys, hooks)
- Unit tests for critical components (hotkey, config)
- Keep UI responsive - no blocking operations on UI thread

## 🔧 Tech Debt & Optimization Opportunities
- [ ] Profile memory allocations during navigation
- [ ] Consider virtualization for search history list
- [ ] Evaluate alternative to WebView2 for lighter footprint
- [ ] Benchmark startup time improvements

## 🐛 Known Issues & Risks
- **WebView2 Runtime dependency:** Need bootstrapper or detection
- **Exclusive fullscreen:** Overlay won't work, need detection/warning
- **Anti-cheat concerns:** Document non-intrusive nature clearly
- **Hotkey conflicts:** Can't guarantee exclusive access

---

**Last Updated:** February 16, 2026  
**Version:** 1.0.0-alpha  
**Status:** 🚧 In Development
