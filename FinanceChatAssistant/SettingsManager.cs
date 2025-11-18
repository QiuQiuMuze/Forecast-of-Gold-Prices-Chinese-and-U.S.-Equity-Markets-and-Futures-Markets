using System;
using System.IO;
using System.Text.Json;

namespace FinanceChatAssistant
{
    /// <summary>
    /// Reads and writes a simple JSON file with the API key.
    /// </summary>
    public class SettingsManager
    {
        private readonly string _settingsPath;

        public SettingsManager()
        {
            var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FinanceChatAssistant");
            Directory.CreateDirectory(folder);
            _settingsPath = Path.Combine(folder, "settings.json");
        }

        public string LoadApiKey()
        {
            try
            {
                if (!File.Exists(_settingsPath))
                {
                    return string.Empty;
                }

                var json = File.ReadAllText(_settingsPath);
                var data = JsonSerializer.Deserialize<SettingsData>(json);
                return data?.ApiKey ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        public void SaveApiKey(string apiKey)
        {
            var data = new SettingsData { ApiKey = apiKey };
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_settingsPath, json);
        }

        private class SettingsData
        {
            public string ApiKey { get; set; } = string.Empty;
        }
    }
}
