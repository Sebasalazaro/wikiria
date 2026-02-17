using System;
using System.Runtime.InteropServices;
using System.Windows;

namespace Wikiria
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        // DLL Hijacking Prevention: Remove current directory from DLL search path
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool SetDllDirectory(string lpPathName);

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // SECURITY: Prevent DLL hijacking by removing current directory from search path
            SetDllDirectory("");

            // Global exception handling
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
            DispatcherUnhandledException += OnDispatcherUnhandledException;

            // Initialize app (single instance check, etc.)
            InitializeApplication();
        }

        private void InitializeApplication()
        {
            // TODO: Check for single instance
            // TODO: Load configuration
            // TODO: Initialize logging
            // TODO: Check WebView2 runtime availability

            // Show main window
            var mainWindow = new MainWindow();
            mainWindow.Show();
        }

        private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var exception = e.ExceptionObject as Exception;
            LogException(exception, "Unhandled Exception");

            // SECURITY: Show generic error message to user, log details internally
            MessageBox.Show(
                "An unexpected error occurred. Please restart the application.\n\nIf this persists, please report the issue on GitHub.",
                "Fatal Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }

        private void OnDispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            LogException(e.Exception, "Dispatcher Unhandled Exception");

            // SECURITY: Generic user-facing message, detailed logging internally
            var userMessage = e.Exception is System.IO.IOException
                ? "Could not access a required file. Please check permissions."
                : "An error occurred. The application will continue running.";

            MessageBox.Show(
                userMessage,
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            e.Handled = true;
        }

        private void LogException(Exception? exception, string context)
        {
            // TODO: Implement proper logging to file
            // SECURITY: Sanitize exception messages to avoid exposing sensitive paths
            var message = exception?.Message ?? "Unknown error";
            var sanitized = Helpers.SecurityValidator.SanitizeLogMessage(message);
            Console.WriteLine($"[{context}] {sanitized}");
        }

        protected override void OnExit(ExitEventArgs e)
        {
            // TODO: Cleanup resources
            // TODO: Unregister hotkeys
            // TODO: Save configuration
            // TODO: Dispose WebView2

            base.OnExit(e);
        }
    }
}
