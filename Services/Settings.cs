using System.IO;
using System.Text.Json;

namespace RefTab.Services
{
    /// <summary>Preferências salvas em %APPDATA%\RefTab\settings.json.</summary>
    public sealed class Settings
    {
        public double Zoom { get; set; } = 1.0;
        public int Aba { get; set; }
        public bool Escuro { get; set; }

        private static string FilePath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RefTab", "settings.json");

        public static Settings Load()
        {
            try
            {
                return File.Exists(FilePath)
                    ? JsonSerializer.Deserialize<Settings>(File.ReadAllText(FilePath)) ?? new Settings()
                    : new Settings();
            }
            catch (Exception)
            {
                return new Settings();
            }
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
                File.WriteAllText(FilePath, JsonSerializer.Serialize(this));
            }
            catch (Exception)
            {
                // preferências são opcionais
            }
        }
    }
}
