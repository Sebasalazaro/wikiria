using System;
using System.IO;
using Newtonsoft.Json;
using Wikiria.Helpers;

namespace Wikiria.Models
{
    /// <summary>
    /// Application configuration model with security validation
    /// </summary>
    public class AppConfig
    {
        // Window settings
        public WindowSettings Window { get; set; } = new WindowSettings();
        
        // Hotkey settings with validation
        private string _globalHotkey = "Ctrl+Shift+W";
        public string GlobalHotkey
        {
            get => _globalHotkey;
            set => _globalHotkey = SecurityValidator.IsValidHotkey(value) ? value : "Ctrl+Shift+W";
        }
        
        // Appearance settings with bounds checking
        private double _opacity = 0.95;
        public double Opacity
        {
            get => _opacity;
            set => _opacity = SecurityValidator.ValidateOpacity(value);
        }
        
        public string Theme { get; set; } = "Dark";
        
        // Behavior settings
        public bool StartWithWindows { get; set; } = false;
        public bool MinimizeToTray { get; set; } = true;
        
        private int _autoHideDelaySeconds = 0;
        public int AutoHideDelaySeconds
        {
            get => _autoHideDelaySeconds;
            set => _autoHideDelaySeconds = Math.Clamp(value, 0, 300); // Max 5 minutes
        }
        
        // Wiki settings with URL validation
        private string _defaultWikiUrl = "https://terraria.wiki.gg";
        public string DefaultWikiUrl
        {
            get => _defaultWikiUrl;
            set => _defaultWikiUrl = SecurityValidator.IsValidWikiUrl(value) ? value : "https://terraria.wiki.gg";
        }
        
        public bool EnableCache { get; set; } = true;
        
        private int _zoomLevel = 100;
        public int ZoomLevel
        {
            get => _zoomLevel;
            set => _zoomLevel = SecurityValidator.ValidateZoomLevel(value);
        }
        
        // Advanced settings
        public bool EnableDevTools { get; set; } = false;
        public bool CheckForUpdates { get; set; } = true;
    }

    public class WindowSettings
    {
        private double _width = 800;
        private double _height = 600;
        
        public double Width
        {
            get => _width;
            set
            {
                var validated = SecurityValidator.ValidateWindowSize(value, _height);
                _width = validated.width;
            }
        }
        
        public double Height
        {
            get => _height;
            set
            {
                var validated = SecurityValidator.ValidateWindowSize(_width, value);
                _height = validated.height;
            }
        }
        
        public double Left { get; set; } = double.NaN; // NaN = center screen
        public double Top { get; set; } = double.NaN;
        public bool RememberPosition { get; set; } = true;
    }
}
