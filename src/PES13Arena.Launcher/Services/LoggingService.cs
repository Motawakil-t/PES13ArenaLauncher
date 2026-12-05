using System.IO;

namespace PES13Arena.Launcher.Services;

public static class LoggingService
{
    private static readonly object Sync = new();

    public static string LogDirectory
    {
        get
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PES13Arena", "Logs");
            Directory.CreateDirectory(path);
            return path;
        }
    }

    public static void Log(Exception exception, string context)
    {
        try
        {
            var file = Path.Combine(LogDirectory, "launcher.log");
            var text = $"[{DateTimeOffset.Now:O}] {context}{Environment.NewLine}{exception}{Environment.NewLine}{new string('-', 72)}{Environment.NewLine}";
            lock (Sync) File.AppendAllText(file, text);
        }
        catch
        {
            // Logging must never crash the launcher.
        }
    }
}
