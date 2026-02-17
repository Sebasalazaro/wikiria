# Development Progress Tracker

## ✅ Completed Tasks

### Phase 0: Project Setup ✅ COMPLETE
- [x] Created ROADMAP.md with detailed 11-phase plan
- [x] Initialized WPF project structure with .NET 8.0
- [x] Created .gitignore for .NET
- [x] Created comprehensive README.md with documentation
- [x] Set up App.xaml with Terraria-themed resources (dark mode, copper/gold accents)
- [x] Created app.manifest for Windows integration
- [x] Set up MainWindow.xaml with transparent borderless UI
- [x] Implemented MainWindow.xaml.cs with WebView2 initialization
- [x] Created AppConfig model class
- [x] Created ConfigManager service with JSON persistence
- [x] Created GlobalHotkeyManager service with Win32 API
- [x] Added all required NuGet packages
- [x] Built project successfully (no errors)
- [x] Tested app launch - working perfectly!

## 🎉 Current Status: PHASE 0 COMPLETE!

**The app is now functional for basic wiki browsing:**
- ✅ Transparent overlay window with dark theme
- ✅ WebView2 loads Terraria wiki
- ✅ Navigation controls working (back/forward/home/refresh)
- ✅ Search bar functional
- ✅ Keyboard shortcuts (ESC, Ctrl+F, Ctrl+K)
- ✅ Security restrictions (blocks external sites & downloads)
- ✅ Draggable window via title bar

## 🚧 Current Sprint: Phase 1 - Core Overlay Features

**Sprint 2 Focus:** Complete the overlay experience

### Priority Tasks:
1. [ ] Integrate global hotkey (Ctrl+Shift+W) to toggle window
2. [ ] Implement system tray integration
3. [ ] Window state persistence (save position/size)
4. [ ] Smooth fade animations
5. [ ] First-run tutorial/welcome message

## 📝 Notes

- Project uses .NET 8.0 with WPF
- WebView2 for embedded browser
- Terraria-themed dark mode UI (copper/gold accents)
- Transparent borderless window design
- Global hotkey set to Ctrl+Shift+W

## 🎯 Today's Goals

1. Get project building successfully
2. Run the app and verify window appears
3. Test WebView2 initialization
4. Verify wiki loads correctly
5. Test basic navigation (back/forward/home)

## 🐛 Known Issues

- Icon file not yet created (Assets/icon.ico)
- GlobalHotkeyManager needs full implementation
- System tray integration not yet implemented
- Settings window not yet created

## 📚 Resources

- [WebView2 Documentation](https://learn.microsoft.com/en-us/microsoft-edge/webview2/)
- [WPF Transparent Windows](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/windows/)
- [Global Hotkeys in WPF](https://stackoverflow.com/questions/48935/how-can-i-register-a-global-hot-key-to-say-ctrlshiftletter-using-wpf-and-ne)
