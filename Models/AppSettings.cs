using System;
using System.IO;
using Newtonsoft.Json;

namespace AliceAI.Models
{
    public class AppSettings
    {
        private static readonly string SettingsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AliceAI",
            "settings.json");

        public SpeechToTextProvider SpeechToTextProvider { get; set; } = SpeechToTextProvider.WindowsSpeechRecognition;
        public string? AzureSpeechApiKey { get; set; }
        public string? AzureSpeechRegion { get; set; } = "eastasia";
        public string? GoogleCloudSpeechApiKey { get; set; }
        public string? OpenAIApiKey { get; set; }

        public static AppSettings Load()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    var json = File.ReadAllText(SettingsPath);
                    return JsonConvert.DeserializeObject<AppSettings>(json) ?? new AppSettings();
                }
            }
            catch (Exception)
            {
                // Ignore errors and return default settings
            }

            return new AppSettings();
        }

        public void Save()
        {
            try
            {
                var directory = Path.GetDirectoryName(SettingsPath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var json = JsonConvert.SerializeObject(this, Formatting.Indented);
                File.WriteAllText(SettingsPath, json);
            }
            catch (Exception)
            {
                // Ignore errors
            }
        }
    }
}


