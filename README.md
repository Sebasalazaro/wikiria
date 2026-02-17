# 🎮 Wikiria - Terraria Wiki Overlay

> In-game wiki access without alt-tabbing. Built with WPF + WebView2.

![Status](https://img.shields.io/badge/status-alpha-orange)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)
![Platform](https://img.shields.io/badge/platform-Windows-0078D6)

## ✨ Features

- 🎯 **Global Hotkey**: Press `Ctrl+Shift+W` anywhere to summon the wiki
- 🪟 **Transparent Overlay**: Non-intrusive, stays on top of your game
- 🔍 **Fast Search**: Instant access to Terraria wiki content
- 🎨 **Dark Theme**: Easy on the eyes during long gaming sessions
- 🔒 **Secure**: No game memory access, no injection, no anti-cheat issues
- ⚡ **Lightweight**: Minimal performance impact (<150MB RAM, <1% CPU)

## 🚀 Getting Started

### Prerequisites

- Windows 10/11 (64-bit)
- .NET 8.0 Runtime (or SDK for development)
- WebView2 Runtime (usually pre-installed on Windows 11)

### Installation

1. Download the latest release from [Releases](https://github.com/yourusername/wikiria/releases)
2. Run the installer
3. Launch Wikiria from Start Menu or system tray
4. Press `Ctrl+Shift+W` while in Terraria to open the wiki!

### Building from Source

```powershell
# Clone the repository
git clone https://github.com/yourusername/wikiria.git
cd wikiria

# Restore dependencies
dotnet restore

# Build the project
dotnet build --configuration Release

# Run the application
dotnet run --project Wikiria
```

## 📖 Usage

1. **Open Overlay**: Press `Ctrl+Shift+W` (configurable in settings)
2. **Search**: Type in the search bar at the top
3. **Navigate**: Browse the wiki normally, back/forward buttons available
4. **Close**: Press `ESC` or click outside, or press the hotkey again
5. **Settings**: Right-click system tray icon → Settings

### Keyboard Shortcuts

| Shortcut | Action |
|----------|--------|
| `Ctrl+Shift+W` | Toggle overlay |
| `ESC` | Close overlay |
| `Ctrl+F` | Focus search bar |
| `Ctrl+K` | Clear search |
| `Ctrl+Plus/Minus` | Zoom in/out |
| `Ctrl+0` | Reset zoom |
| `F1` | Show help |

## ⚙️ Configuration

Settings are stored in `%APPDATA%\Wikiria\config.json`

```json
{
  "hotkey": "Ctrl+Shift+W",
  "opacity": 0.95,
  "startWithWindows": false,
  "defaultUrl": "https://terraria.wiki.gg",
  "windowSize": { "width": 800, "height": 600 },
  "theme": "dark"
}
```

## 🎮 Game Compatibility

✅ **Fully Compatible**
- Windowed mode
- Borderless window mode
- Multiple monitors

⚠️ **Limited Support**
- Exclusive fullscreen (overlay won't show - switch to borderless)

## 🛡️ Security & Safety

Wikiria is designed to be 100% safe for use with Terraria:

- ✅ Uses only standard Windows overlay APIs
- ✅ No memory reading from game process
- ✅ No DLL injection or hooking
- ✅ No game file modifications
- ✅ Restricts web navigation to official wiki only
- ✅ No anti-cheat conflicts

## 🤝 Contributing

Contributions are welcome! Please check out our [ROADMAP.md](ROADMAP.md) for planned features.

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- [Terraria Wiki](https://terraria.wiki.gg) for the amazing community resource
- [Microsoft WebView2](https://developer.microsoft.com/microsoft-edge/webview2/) for the embedded browser
- Re-Logic for creating Terraria

## 📞 Support

- 🐛 **Bug Reports**: [GitHub Issues](https://github.com/yourusername/wikiria/issues)
- 💬 **Discussions**: [GitHub Discussions](https://github.com/yourusername/wikiria/discussions)
- 📧 **Email**: your.email@example.com

---

**Note**: Wikiria is not affiliated with or endorsed by Re-Logic or the Terraria Wiki team. This is a fan-made tool for personal use.
