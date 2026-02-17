using System;
using System.Text.RegularExpressions;

namespace Wikiria.Helpers
{
    /// <summary>
    /// Security validation helpers for user input and configuration
    /// </summary>
    public static class SecurityValidator
    {
        private static readonly Regex HotkeyRegex = new Regex(
            @"^(Ctrl\+)?(Shift\+)?(Alt\+)?(Win\+)?[A-Z0-9]$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase
        );

        /// <summary>
        /// Validates hotkey string format
        /// </summary>
        public static bool IsValidHotkey(string hotkey)
        {
            if (string.IsNullOrWhiteSpace(hotkey))
                return false;

            return HotkeyRegex.IsMatch(hotkey);
        }

        /// <summary>
        /// Validates URL is HTTPS and from allowed domains
        /// </summary>
        public static bool IsValidWikiUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;

            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
                return false;

            // Must be HTTPS
            if (uri.Scheme != Uri.UriSchemeHttps)
                return false;

            // Must be from allowed domains
            var host = uri.Host.ToLowerInvariant();
            if (!host.EndsWith("wiki.gg") && 
                !host.EndsWith("fandom.com") &&
                !host.EndsWith("gamepedia.com"))
                return false;

            // Prevent path traversal in hostname
            if (host.Contains(".."))
                return false;

            // DNS hostname length limit
            if (host.Length > 253)
                return false;

            return true;
        }

        /// <summary>
        /// Validates domain is allowed for WebView2 navigation
        /// </summary>
        public static bool IsAllowedDomain(string host)
        {
            if (string.IsNullOrWhiteSpace(host))
                return false;

            host = host.ToLowerInvariant();

            // Whitelist of allowed domains
            return host.Contains("terraria.wiki.gg") ||
                   host.Contains("static.wikia.net") ||
                   host.Contains("static.wiki.gg") ||
                   host.Contains("vignette.wikia.nocookie.net");
        }

        /// <summary>
        /// Validates opacity value is in safe range
        /// </summary>
        public static double ValidateOpacity(double opacity)
        {
            return Math.Clamp(opacity, 0.5, 1.0);
        }

        /// <summary>
        /// Validates zoom level is in reasonable range
        /// </summary>
        public static int ValidateZoomLevel(int zoomLevel)
        {
            return Math.Clamp(zoomLevel, 50, 200);
        }

        /// <summary>
        /// Validates window dimensions are reasonable
        /// </summary>
        public static (double width, double height) ValidateWindowSize(double width, double height)
        {
            width = Math.Clamp(width, 400, 4096);
            height = Math.Clamp(height, 300, 2160);
            return (width, height);
        }

        /// <summary>
        /// Sanitizes log messages to remove sensitive information
        /// </summary>
        public static string SanitizeLogMessage(string message)
        {
            if (string.IsNullOrEmpty(message))
                return message;

            // Remove usernames from paths
            message = Regex.Replace(message, @"C:\\Users\\[^\\]+", @"C:\Users\***", RegexOptions.IgnoreCase);
            
            // Remove potential tokens/keys
            message = Regex.Replace(message, @"(token|key|password)=[^\s&]+", "$1=***", RegexOptions.IgnoreCase);
            
            return message;
        }
    }
}
