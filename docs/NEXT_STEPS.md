# 🎯 Next Steps - Sprint 1 Completion

## ✅ What We've Accomplished

### Phase 0: Project Setup (COMPLETE)
- ✅ Created comprehensive ROADMAP.md with 11 development phases
- ✅ Initialized .NET 8 WPF project with proper structure
- ✅ Added all required NuGet packages (WebView2, PInvoke, Newtonsoft.Json)
- ✅ Created beautiful Terraria-themed dark UI with copper/gold accents
- ✅ Implemented transparent borderless window
- ✅ WebView2 integration with security restrictions
- ✅ Basic navigation controls (back/forward/home/refresh)
- ✅ Search bar with placeholder text
- ✅ Keyboard shortcuts (ESC, Ctrl+F, Ctrl+K)
- ✅ Configuration management system (AppConfig + ConfigManager)
- ✅ Global hotkey manager stub (ready for Phase 2)
- ✅ App builds successfully with no errors
- ✅ App runs and displays overlay window

### Current State
The app is **fully functional** for basic wiki browsing:
- Opens with a transparent dark-themed window
- Loads terraria.wiki.gg in WebView2
- Navigation works (back/forward/home buttons)
- Search functionality (press Enter to search)
- Keyboard shortcuts work (ESC to close, Ctrl+F to focus search)
- Window can be dragged by title bar
- Proper security: blocks external navigation and downloads

## 🚧 What's Missing (Priority Order)

### HIGH PRIORITY - Core Functionality

#### 1. Global Hotkey Implementation ⭐
**Status:** Stub created, needs full implementation  
**Location:** `Services/GlobalHotkeyManager.cs`  
**Tasks:**
- [ ] Test current Ctrl+Shift+W implementation
- [ ] Add proper error handling for hotkey conflicts
- [ ] Integrate with MainWindow to toggle show/hide
- [ ] Add notification when hotkey registration fails
- [ ] Test with Terraria running

**Why Important:** This is THE core feature that makes the app useful in-game.

#### 2. System Tray Integration 🔔
**Status:** Not started  
**Tasks:**
- [ ] Create NotifyIcon in App.xaml.cs
- [ ] Add tray icon (create simple icon in Assets/)
- [ ] Context menu: Show, Settings, Exit
- [ ] Double-click tray icon to toggle window
- [ ] Minimize to tray instead of taskbar
- [ ] Show balloon tip on first run

**Why Important:** Users expect overlay apps to sit in the tray, not clutter taskbar.

#### 3. Window State Persistence 💾
**Status:** ConfigManager ready, window integration missing  
**Tasks:**
- [ ] Save window size/position on close
- [ ] Restore window size/position on open
- [ ] Handle multi-monitor scenarios
- [ ] Keep window within screen bounds
- [ ] Save last opened wiki page

**Why Important:** Better UX - window appears exactly where user left it.

### MEDIUM PRIORITY - Polish & UX

#### 4. Smooth Animations ✨
**Tasks:**
- [ ] Fade in/out animation when showing/hiding (200ms)
- [ ] Smooth resize transitions
- [ ] Loading spinner animation for WebView

**Why Important:** Makes the app feel professional and polished.

#### 5. First-Run Experience 📚
**Tasks:**
- [ ] Detect first run (check config)
- [ ] Show welcome message with instructions
- [ ] Explain hotkey usage
- [ ] Offer to start with Windows
- [ ] Create simple tutorial overlay

**Why Important:** Users need to know how to use the hotkey!

#### 6. Settings Window ⚙️
**Status:** Button exists, window not implemented  
**Tasks:**
- [ ] Create SettingsWindow.xaml
- [ ] Hotkey customization UI
- [ ] Opacity slider (70-100%)
- [ ] Start with Windows toggle
- [ ] Theme selection dropdown
- [ ] Test all settings save/load correctly

**Why Important:** Power users will want customization options.

### LOW PRIORITY - Nice to Have

#### 7. Application Icon 🎨
**Tasks:**
- [ ] Design or find Terraria-themed icon
- [ ] Create icon.ico file (16x16, 32x32, 48x48, 256x256)
- [ ] Uncomment ApplicationIcon in .csproj
- [ ] Set same icon for NotifyIcon

#### 8. Performance Optimizations ⚡
**Tasks:**
- [ ] Lazy-load WebView2 (initialize on first show)
- [ ] Set WebView2 memory limits
- [ ] Profile startup time
- [ ] Test with Terraria running (measure FPS impact)

#### 9. Error Handling & Logging 📝
**Tasks:**
- [ ] Create Logger class
- [ ] Log to %APPDATA%/Wikiria/logs/
- [ ] Better error messages for WebView2 missing
- [ ] Graceful degradation if hotkey fails
- [ ] Crash recovery (save state)

#### 10. Offline Mode 🌐
**Tasks:**
- [ ] Detect when offline
- [ ] Show friendly message
- [ ] Cache popular wiki pages
- [ ] Enable offline browsing

## 🎯 Recommended Sprint 2 Focus

**Goal:** Complete core overlay functionality

**Must-Have Tasks:**
1. ✅ Global Hotkey Integration (test current implementation)
2. ✅ System Tray Support (minimize to tray)
3. ✅ Window State Persistence (remember position)

**Should-Have Tasks:**
4. Smooth fade animations
5. First-run tutorial
6. Application icon

**Stretch Goals:**
7. Basic settings window
8. Performance testing with Terraria

## 🧪 Testing Checklist

Before considering Sprint 2 complete, test:
- [ ] Hotkey works from Terraria (windowed mode)
- [ ] Hotkey works from Terraria (borderless window)
- [ ] Window stays on top of game
- [ ] No FPS drop in Terraria (<1% CPU usage)
- [ ] Minimize to tray works
- [ ] Double-click tray icon shows/hides
- [ ] Window position persists after restart
- [ ] Multiple monitor support works
- [ ] Search works correctly
- [ ] Navigation restricted to terraria.wiki.gg
- [ ] Downloads are blocked

## 📝 How to Continue Development

### To work on Global Hotkey:
1. Open `Services/GlobalHotkeyManager.cs`
2. The basic implementation is already there
3. Integrate in `App.xaml.cs` OnStartup
4. Hook HotkeyPressed event to toggle MainWindow visibility

### To work on System Tray:
1. Open `App.xaml.cs`
2. Add `using System.Windows.Forms` (for NotifyIcon)
3. Create NotifyIcon in InitializeApplication()
4. Add context menu with MenuItemCollection
5. Handle icon click events

### To work on Window Persistence:
1. Open `MainWindow.xaml.cs`
2. Load ConfigManager.Config.Window in Window_Loaded
3. Set Width, Height, Left, Top from config
4. Save current values in Window_Closing event
5. Call ConfigManager.SaveConfig()

## 🐛 Known Issues to Fix

1. **Icon missing:** Create icon or keep commented out
2. **DevTools enabled:** Should be disabled in Release build
3. **No single instance check:** App can be launched multiple times
4. **Hotkey not integrated:** Manager exists but not connected to UI
5. **Minimize button doesn't go to tray:** Currently just hides window

## 📚 Useful Resources

- **Global Hotkeys:** Already implemented with Win32 API in GlobalHotkeyManager
- **System Tray:** Use `System.Windows.Forms.NotifyIcon`
- **WebView2 Docs:** https://learn.microsoft.com/en-us/microsoft-edge/webview2/
- **WPF Animations:** Use Storyboard with DoubleAnimation for Opacity

## 🎮 Testing with Terraria

1. Open Terraria in windowed or borderless window mode
2. Run Wikiria: `dotnet run`
3. Press Ctrl+Shift+W while in Terraria (once integrated)
4. Verify overlay appears on top
5. Test searching for items/NPCs
6. Verify no game performance impact

---

**Status:** Phase 0 Complete ✅ | Phase 1 Partially Complete (60%) | Ready for Sprint 2  
**Next Sprint Goal:** Full overlay functionality with hotkey + tray integration
