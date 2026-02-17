using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace Wikiria.Services
{
    /// <summary>
    /// Manages global hotkey registration and handling
    /// TODO: Full implementation in Phase 2
    /// </summary>
    public class GlobalHotkeyManager : IDisposable
    {
        // Win32 API imports
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        // Hotkey modifiers
        private const uint MOD_ALT = 0x0001;
        private const uint MOD_CONTROL = 0x0002;
        private const uint MOD_SHIFT = 0x0004;
        private const uint MOD_WIN = 0x0008;

        // WM_HOTKEY message
        private const int WM_HOTKEY = 0x0312;

        private IntPtr _windowHandle;
        private HwndSource? _source;
        private int _hotkeyId = 1;
        private bool _isRegistered = false;

        public event EventHandler? HotkeyPressed;

        /// <summary>
        /// Registers the global hotkey
        /// </summary>
        public bool RegisterHotkey(Window window, string hotkeyString = "Ctrl+Shift+W")
        {
            try
            {
                // Get window handle
                var helper = new WindowInteropHelper(window);
                _windowHandle = helper.Handle;

                // Add hook for WM_HOTKEY messages
                _source = HwndSource.FromHwnd(_windowHandle);
                _source?.AddHook(HotkeyHook);

                // Parse hotkey string and register
                ParseAndRegisterHotkey(hotkeyString);

                _isRegistered = true;
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to register hotkey: {ex.Message}");
                return false;
            }
        }

        private void ParseAndRegisterHotkey(string hotkeyString)
        {
            // TODO: Implement proper hotkey parsing
            // For now, hardcode Ctrl+Shift+W
            uint modifiers = MOD_CONTROL | MOD_SHIFT;
            uint key = 0x57; // W key

            if (!RegisterHotKey(_windowHandle, _hotkeyId, modifiers, key))
            {
                throw new InvalidOperationException("Failed to register hotkey. It may already be in use.");
            }
        }

        private IntPtr HotkeyHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_HOTKEY)
            {
                // Hotkey was pressed
                HotkeyPressed?.Invoke(this, EventArgs.Empty);
                handled = true;
            }

            return IntPtr.Zero;
        }

        public void Dispose()
        {
            if (_isRegistered && _windowHandle != IntPtr.Zero)
            {
                UnregisterHotKey(_windowHandle, _hotkeyId);
                _isRegistered = false;
            }

            if (_source != null)
            {
                _source.RemoveHook(HotkeyHook);
                _source = null;
            }
        }
    }
}
