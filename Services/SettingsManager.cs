using System;
using System.IO;
using Newtonsoft.Json;

namespace SysMonDashboard.Services
{
    /// Менеджер настроек приложения
    public static class SettingsManager
    {
        private static readonly string SettingsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SysMonDashboard",
            "settings.json");

        private static AppSettings _settings = new AppSettings();

        public static int UpdateInterval
        {
            get => _settings.UpdateInterval;
            set
            {
                _settings.UpdateInterval = value;
                Save();
            }
        }

        public static void Initialize()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    var json = File.ReadAllText(SettingsPath);
                    _settings = JsonConvert.DeserializeObject<AppSettings>(json) ?? new AppSettings();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Ошибка загрузки настроек: {ex.Message}");
            }
        }

        public static void Save()
        {
            try
            {
                var directory = Path.GetDirectoryName(SettingsPath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var json = JsonConvert.SerializeObject(_settings, Formatting.Indented);
                File.WriteAllText(SettingsPath, json);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Ошибка сохранения настроек: {ex.Message}");
            }
        }

        private class AppSettings
        {
            public int UpdateInterval { get; set; } = 1; // Секунды
        }
    }
}

