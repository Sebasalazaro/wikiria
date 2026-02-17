# 📁 Project Structure

```
Wikiria/
├── 📄 README.md                    # Project documentation
├── 📄 ROADMAP.md                   # Detailed 11-phase development plan
├── 📄 PROGRESS.md                  # Current development progress tracker
├── 📄 NEXT_STEPS.md                # Sprint 2 priorities and tasks
├── 📄 .gitignore                   # Git ignore rules for .NET
├── 📄 Wikiria.csproj               # Project file with dependencies
├── 📄 app.manifest                 # Windows integration manifest
│
├── 📄 App.xaml                     # Application resources & styling
├── 📄 App.xaml.cs                  # Application startup logic
├── 📄 MainWindow.xaml              # Main overlay window UI
├── 📄 MainWindow.xaml.cs           # Main window logic & WebView2
│
├── 📁 Models/
│   └── 📄 AppConfig.cs             # Configuration data model
│
├── 📁 Services/
│   ├── 📄 ConfigManager.cs         # JSON configuration persistence
│   └── 📄 GlobalHotkeyManager.cs   # Win32 global hotkey handler
│
├── 📁 Assets/                      # Icons and resources (placeholder)
│
├── 📁 bin/                         # Build output (ignored)
└── 📁 obj/                         # Build temp files (ignored)
```

## 📊 Project Statistics

- **Language:** C# with WPF
- **Framework:** .NET 8.0 (Windows)
- **Lines of Code:** ~600+ lines
- **Files Created:** 12 files
- **Build Status:** ✅ Builds successfully
- **Run Status:** ✅ Runs and displays overlay

## 🔑 Key Files Explained

### Core Application
- **App.xaml**: Defines global styles, colors, and resources. Terraria-themed dark mode with copper/gold accents.
- **App.xaml.cs**: Application startup, global exception handling, initialization logic.
- **MainWindow.xaml**: The overlay window UI with title bar, search bar, and WebView2.
- **MainWindow.xaml.cs**: Window behavior, WebView2 initialization, keyboard shortcuts, navigation.

### Configuration System
- **Models/AppConfig.cs**: Configuration data structure (window size, hotkey, theme, etc.)
- **Services/ConfigManager.cs**: Loads/saves JSON config to `%APPDATA%/Wikiria/config.json`

### Global Hotkey System
- **Services/GlobalHotkeyManager.cs**: Win32 API wrapper for registering Ctrl+Shift+W hotkey

### Documentation
- **README.md**: User-facing documentation with features, installation, usage
- **ROADMAP.md**: Complete development plan with 11 phases (detailed tasks)
- **PROGRESS.md**: Current status and completed tasks
- **NEXT_STEPS.md**: Sprint 2 priorities and testing checklist

## 🎨 UI Theme

**Color Palette:**
- Primary Background: `#1a1a1a` (95% opacity)
- Secondary Background: `#2a2a2a`
- Tertiary Background: `#3a3a3a`
- Accent Copper: `#cd7f32` (Terraria copper ore)
- Accent Gold: `#ffd700` (Terraria gold ore)
- Text Primary: `#e0e0e0`
- Text Secondary: `#b0b0b0`

**Window Style:**
- Borderless with rounded corners (8px radius)
- Drop shadow effect
- Transparent background
- Always on top (Topmost=True)
- Not shown in taskbar

## 🔧 NuGet Dependencies

```xml
Microsoft.Web.WebView2            v1.0.2210.55
PInvoke.User32                    v0.7.124
PInvoke.Kernel32                  v0.7.124
Newtonsoft.Json                   v13.0.3
System.Drawing.Common             v8.0.0
```

## 🎯 Configuration Location

**User Config:** `%APPDATA%\Wikiria\config.json`  
**WebView2 Cache:** `%APPDATA%\Wikiria\WebView2Cache\`  
**Logs (future):** `%APPDATA%\Wikiria\logs\`

## 🚀 How to Build & Run

```powershell
# Navigate to project directory
cd "c:\Users\sebas\Desktop\Yggdrasil\Coding\Projects\Wikiria"

# Restore dependencies (if needed)
dotnet restore

# Build the project
dotnet build

# Run the application
dotnet run

# Build for release
dotnet build --configuration Release

# Publish single-file executable
dotnet publish -c Release -r win-x64 --self-contained false /p:PublishSingleFile=true
```

## 🎮 Current Features

✅ **Working:**
- Transparent overlay window
- Dark theme UI with Terraria colors
- WebView2 loads terraria.wiki.gg
- Search bar (press Enter to search)
- Navigation buttons (back/forward/home/refresh)
- Keyboard shortcuts:
  - `ESC` - Close overlay
  - `Ctrl+F` - Focus search bar
  - `Ctrl+K` - Clear search
- Security restrictions:
  - Blocks navigation to non-wiki domains
  - Blocks file downloads
  - Custom User-Agent header
- Draggable window (click title bar)
- Window resizing
- Always stays on top

⏳ **Not Yet Implemented:**
- Global hotkey integration (code exists, not connected)
- System tray icon
- Window position persistence
- Smooth animations
- Settings window
- First-run tutorial

## 📈 Development Progress

**Phase 0: Project Setup** → ✅ 100% Complete  
**Phase 1: Basic Window** → ⏳ 60% Complete  
**Phase 2: Global Hotkey** → ⏳ 20% Complete (stub ready)  
**Phase 3: WebView2** → ✅ 95% Complete  
**Phase 4: Search & UI** → ⏳ 40% Complete  
**Phase 5-11:** Not started

## 🎯 Next Milestone

**Goal:** Complete core overlay functionality (Sprint 2)
- Integrate global hotkey to show/hide window
- Add system tray support
- Implement window state persistence
- Test with Terraria running

---

**Project Started:** February 16, 2026  
**Last Updated:** February 16, 2026  
**Version:** 1.0.0-alpha
