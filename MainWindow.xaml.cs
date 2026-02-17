using System;
using System.Windows;
using System.Windows.Input;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using Wikiria.Helpers;

namespace Wikiria
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const string DEFAULT_WIKI_URL = "https://terraria.wiki.gg";
        private bool isSearchBoxPlaceholder = true;

        public MainWindow()
        {
            InitializeComponent();
            
            // Center window on screen
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            await InitializeWebView();
        }

        private async System.Threading.Tasks.Task InitializeWebView()
        {
            try
            {
                // Initialize WebView2
                var env = await CoreWebView2Environment.CreateAsync(
                    userDataFolder: System.IO.Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                        "Wikiria",
                        "WebView2Cache"
                    )
                );

                await WikiWebView.EnsureCoreWebView2Async(env);

                // Configure WebView2 settings
                ConfigureWebView();

                // Navigate to default URL
                WikiWebView.CoreWebView2.Navigate(DEFAULT_WIKI_URL);

                // Hide loading indicator
                LoadingPanel.Visibility = Visibility.Collapsed;
                WikiWebView.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                // SECURITY: Generic error message, no internal details exposed
                MessageBox.Show(
                    "Failed to initialize browser component.\n\nPlease ensure WebView2 Runtime is installed from:\nhttps://go.microsoft.com/fwlink/p/?LinkId=2124703",
                    "Initialization Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                
                // Log actual error for debugging (sanitized)
                Console.WriteLine(SecurityValidator.SanitizeLogMessage(ex.Message));
            }
        }

        private void ConfigureWebView()
        {
            var settings = WikiWebView.CoreWebView2.Settings;
            
            // SECURITY: Hardened WebView2 settings
#if DEBUG
            settings.AreDevToolsEnabled = true;  // Debug only
#else
            settings.AreDevToolsEnabled = false; // Disable in release
#endif
            settings.AreDefaultContextMenusEnabled = true;
            settings.IsStatusBarEnabled = false;
            settings.AreDefaultScriptDialogsEnabled = false;  // Prevent alert() spam
            settings.IsBuiltInErrorPageEnabled = false;       // Use custom error pages
            settings.IsSwipeNavigationEnabled = false;
            settings.IsGeneralAutofillEnabled = false;        // No autofill for security
            settings.IsPasswordAutosaveEnabled = false;       // No password saving
            
            // SECURITY: Block all downloads
            WikiWebView.CoreWebView2.DownloadStarting += (s, e) =>
            {
                e.Cancel = true;
                MessageBox.Show(
                    "Downloads are disabled for security.",
                    "Download Blocked",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            };

            // SECURITY: Strict navigation whitelist
            WikiWebView.CoreWebView2.NavigationStarting += (s, e) =>
            {
                var uri = new Uri(e.Uri);
                
                // Use security validator for domain checking
                if (!SecurityValidator.IsAllowedDomain(uri.Host))
                {
                    e.Cancel = true;
                    MessageBox.Show(
                        "Navigation to external sites is restricted for security.\n\nAllowed: terraria.wiki.gg",
                        "Navigation Blocked",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            };
            
            // SECURITY: Block new window popups
            WikiWebView.CoreWebView2.NewWindowRequested += (s, e) =>
            {
                e.Handled = true; // Block all popups
            };
            
            // SECURITY: Monitor and log permission requests
            WikiWebView.CoreWebView2.PermissionRequested += (s, e) =>
            {
                // Deny all permission requests (camera, microphone, geolocation, etc.)
                e.State = CoreWebView2PermissionState.Deny;
                Console.WriteLine($"Denied permission request: {e.PermissionKind}");
            };

            // Update navigation buttons state
            WikiWebView.CoreWebView2.NavigationCompleted += (s, e) =>
            {
                BackButton.IsEnabled = WikiWebView.CoreWebView2.CanGoBack;
                ForwardButton.IsEnabled = WikiWebView.CoreWebView2.CanGoForward;
            };

            // SECURITY: Custom User-Agent for identification
            settings.UserAgent = $"Wikiria/1.0 (Windows NT; Win64; x64) WebView2/{CoreWebView2Environment.GetAvailableBrowserVersionString()}";
        }

        #region Title Bar Events

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                DragMove();
            }
        }

        #endregion

        #region Button Events

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Open settings window
            MessageBox.Show("Settings coming soon!", "Settings", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Minimize to system tray instead
            Hide();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Hide();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (WikiWebView.CoreWebView2?.CanGoBack == true)
            {
                WikiWebView.CoreWebView2.GoBack();
            }
        }

        private void ForwardButton_Click(object sender, RoutedEventArgs e)
        {
            if (WikiWebView.CoreWebView2?.CanGoForward == true)
            {
                WikiWebView.CoreWebView2.GoForward();
            }
        }

        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            WikiWebView.CoreWebView2?.Navigate(DEFAULT_WIKI_URL);
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            WikiWebView.CoreWebView2?.Reload();
        }

        #endregion

        #region Search Box Events

        private void SearchBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (isSearchBoxPlaceholder)
            {
                SearchBox.Text = "";
                isSearchBoxPlaceholder = false;
            }
        }

        private void SearchBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchBox.Text))
            {
                SearchBox.Text = "Search Terraria Wiki...";
                isSearchBoxPlaceholder = true;
            }
        }

        private void SearchBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && !isSearchBoxPlaceholder && !string.IsNullOrWhiteSpace(SearchBox.Text))
            {
                PerformSearch(SearchBox.Text);
            }
        }

        private void PerformSearch(string query)
        {
            var searchUrl = $"{DEFAULT_WIKI_URL}/wiki/Special:Search?query={Uri.EscapeDataString(query)}";
            WikiWebView.CoreWebView2?.Navigate(searchUrl);
        }

        #endregion

        #region Keyboard Shortcuts

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            // ESC to close
            if (e.Key == Key.Escape)
            {
                Hide();
                e.Handled = true;
            }
            // Ctrl+F to focus search
            else if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control)
            {
                SearchBox.Focus();
                SearchBox.SelectAll();
                e.Handled = true;
            }
            // Ctrl+K to clear search
            else if (e.Key == Key.K && Keyboard.Modifiers == ModifierKeys.Control)
            {
                SearchBox.Clear();
                SearchBox.Focus();
                e.Handled = true;
            }
        }

        #endregion
    }
}
