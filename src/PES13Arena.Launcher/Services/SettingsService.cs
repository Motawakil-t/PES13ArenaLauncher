using System.IO;
using System.Runtime.Serialization.Json;
using PES13Arena.Launcher.Models;

namespace PES13Arena.Launcher.Services;

public sealed class SettingsService
{
    private readonly string _settingsPath;

    public SettingsService()
    {
        var root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PES13Arena");
        Directory.CreateDirectory(root);
        _settingsPath = Path.Combine(root, "settings.json");
    }

    public AppSettings Load()
    {
        try
        {
            if (!File.Exists(_settingsPath)) return new AppSettings();
            using var stream = new FileStream(_settingsPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            var serializer = new DataContractJsonSerializer(typeof(AppSettings));
            return serializer.ReadObject(stream) as AppSettings ?? new AppSettings();
        }
        catch (Exception ex)
        {
            LoggingService.Log(ex, "SettingsService.Load");
            return new AppSettings();
        }
    }

    public void Save(AppSettings settings)
    {
        if (settings is null) throw new ArgumentNullException(nameof(settings));
        var temporaryPath = _settingsPath + ".tmp";
        try
        {
            var serializer = new DataContractJsonSerializer(typeof(AppSettings));
            using (var stream = new FileStream(temporaryPath, FileMode.Create, FileAccess.Write, FileShare.None))
                serializer.WriteObject(stream, settings);

            if (File.Exists(_settingsPath))
                File.Replace(temporaryPath, _settingsPath, null);
            else
                File.Move(temporaryPath, _settingsPath);
        }
        catch (Exception ex)
        {
            LoggingService.Log(ex, "SettingsService.Save");
            try { if (File.Exists(temporaryPath)) File.Delete(temporaryPath); } catch { }
        }
    }
}
