using System.Diagnostics;
using Microsoft.Win32;

namespace PES13Arena.Launcher.Services;

public sealed class GameValidationResult
{
    public GameValidationResult(bool isValid, string? installPath, string? executablePath,
        string statusKey, string? executableVersion, string? errorDetail)
    {
        IsValid = isValid;
        InstallPath = installPath;
        ExecutablePath = executablePath;
        StatusKey = statusKey;
        ExecutableVersion = executableVersion;
        ErrorDetail = errorDetail;
    }

    public bool IsValid { get; }
    public string? InstallPath { get; }
    public string? ExecutablePath { get; }
    public string StatusKey { get; }
    public string? ExecutableVersion { get; }
    public string? ErrorDetail { get; }
}

public sealed class GameDiscoveryService
{
    private const string ExecutableName = "pes2013.exe";

    public GameValidationResult Validate(string? configuredPath)
    {
        var folder = NormalizeFolder(configuredPath);
        if (string.IsNullOrWhiteSpace(folder))
            return new GameValidationResult(false, null, null, "GameNotSelected", null, null);

        var executable = Path.Combine(folder, ExecutableName);
        if (!File.Exists(executable))
            return new GameValidationResult(false, folder, executable, "GameMissing", null, null);

        try
        {
            if (!IsPortableExecutable(executable))
                return new GameValidationResult(false, folder, executable, "GameInvalid", null, "The selected file is not a valid Windows PE executable.");

            var version = FileVersionInfo.GetVersionInfo(executable).FileVersion;
            return new GameValidationResult(true, folder, executable, "GameFound", version, null);
        }
        catch (Exception ex)
        {
            LoggingService.Log(ex, "GameDiscoveryService.Validate");
            return new GameValidationResult(true, folder, executable, "GameFound", null, "Version metadata could not be read.");
        }
    }

    private static bool IsPortableExecutable(string path)
    {
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            if (stream.Length < 256) return false;

            var dosHeader = new byte[64];
            if (!ReadExactly(stream, dosHeader)) return false;
            if (dosHeader[0] != (byte)'M' || dosHeader[1] != (byte)'Z') return false;

            var peOffset = BitConverter.ToInt32(dosHeader, 0x3C);
            if (peOffset < 64 || peOffset > stream.Length - 4) return false;

            stream.Position = peOffset;
            var signature = new byte[4];
            if (!ReadExactly(stream, signature)) return false;
            return signature[0] == (byte)'P' && signature[1] == (byte)'E' &&
                   signature[2] == 0 && signature[3] == 0;
        }
        catch (IOException)
        {
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }
    }

    private static bool ReadExactly(Stream stream, byte[] buffer)
    {
        var offset = 0;
        while (offset < buffer.Length)
        {
            var read = stream.Read(buffer, offset, buffer.Length - offset);
            if (read <= 0) return false;
            offset += read;
        }
        return true;
    }

    public string? Discover()
    {
        foreach (var candidate in GetCandidateFolders())
        {
            var result = Validate(candidate);
            if (result.IsValid) return result.InstallPath;
        }

        foreach (var registryPath in ReadRegistryInstallPaths())
        {
            var result = Validate(registryPath);
            if (result.IsValid) return result.InstallPath;
        }

        return null;
    }

    public static string? NormalizeFolder(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return null;

        try
        {
            var fullPath = Path.GetFullPath(path.Trim().Trim('"'));
            if (File.Exists(fullPath) && string.Equals(Path.GetFileName(fullPath), ExecutableName, StringComparison.OrdinalIgnoreCase))
                return Path.GetDirectoryName(fullPath);
            return fullPath;
        }
        catch
        {
            return null;
        }
    }

    private static IEnumerable<string> GetCandidateFolders()
    {
        yield return @"D:\Games\PES 2013 Afghanistan";
        yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "KONAMI", "Pro Evolution Soccer 2013");
        yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "KONAMI", "Pro Evolution Soccer 2013");
        yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Pro Evolution Soccer 2013");
    }

    private static IEnumerable<string> ReadRegistryInstallPaths()
    {
        var keys = new[]
        {
            (RegistryHive.CurrentUser, RegistryView.Registry32, @"Software\KONAMI\PES2013"),
            (RegistryHive.LocalMachine, RegistryView.Registry32, @"Software\KONAMI\PES2013"),
            (RegistryHive.LocalMachine, RegistryView.Registry64, @"Software\KONAMI\PES2013"),
            (RegistryHive.CurrentUser, RegistryView.Registry32, @"Software\KONAMI\Pro Evolution Soccer 2013")
        };

        foreach (var (hive, view, subKey) in keys)
        {
            string? value = null;
            try
            {
                using var baseKey = RegistryKey.OpenBaseKey(hive, view);
                using var key = baseKey.OpenSubKey(subKey, writable: false);
                value = key?.GetValue("InstallDir") as string ?? key?.GetValue("Path") as string;
            }
            catch (Exception ex)
            {
                LoggingService.Log(ex, "GameDiscoveryService.ReadRegistryInstallPaths");
            }

            if (!string.IsNullOrWhiteSpace(value)) yield return value;
        }
    }
}
