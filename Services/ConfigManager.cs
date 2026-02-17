using System;
using System.IO;
using Newtonsoft.Json;
using Wikiria.Models;

namespace Wikiria.Services
{
    /// <summary>
    /// Manages application configuration persistence
    /// </summary>
    public class ConfigManager
    {
        private static readonly string ConfigDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Wikiria"
        );

        private static readonly string ConfigFilePath = Path.Combine(ConfigDirectory, "config.json");

        private AppConfig? _currentConfig;

        public AppConfig Config => _currentConfig ??= LoadConfig();

        /// <summary>
        /// Loads configuration from file or creates default
        /// </summary>
        public AppConfig LoadConfig()
        {
            try
            {
                if (!Directory.Exists(ConfigDirectory))
                {
                    Directory.CreateDirectory(ConfigDirectory);
                }

                if (File.Exists(ConfigFilePath))
                {
                    var json = File.ReadAllText(ConfigFilePath);
                    var config = JsonConvert.DeserializeObject<AppConfig>(json);
                    
                    if (config != null)
                    {
                        return config;
                    }
                }

                // Return default config if file doesn't exist
                return CreateDefaultConfig();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading config: {ex.Message}");
                return CreateDefaultConfig();
            }
        }

        /// <summary>
        /// Saves configuration to file
        /// </summary>
        public void SaveConfig()
        {
            try
            {
                if (!Directory.Exists(ConfigDirectory))
                {
                    Directory.CreateDirectory(ConfigDirectory);
                }

                var json = JsonConvert.SerializeObject(Config, Formatting.Indented);
                File.WriteAllText(ConfigFilePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving config: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Creates a default configuration
        /// </summary>
        private AppConfig CreateDefaultConfig()
        {
            var config = new AppConfig();
            
            // Save default config to file
            try
            {
                _currentConfig = config;
                SaveConfig();
            }
            catch
            {
                // Ignore save errors for default config
            }

            return config;
        }

        /// <summary>
        /// Resets configuration to defaults
        /// </summary>
        public void ResetToDefaults()
        {
            _currentConfig = CreateDefaultConfig();
        }
    }
}
