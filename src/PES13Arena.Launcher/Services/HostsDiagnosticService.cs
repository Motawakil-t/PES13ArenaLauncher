using System.IO;

namespace PES13Arena.Launcher.Services;

public sealed class HostsDiagnosticResult
{
    public HostsDiagnosticResult(bool succeeded, int matchingEntries, string? detail)
    {
        Succeeded = succeeded;
        MatchingEntries = matchingEntries;
        Detail = detail;
    }

    public bool Succeeded { get; }
    public int MatchingEntries { get; }
    public string? Detail { get; }
}

public sealed class HostsDiagnosticService
{
    private static readonly string[] SearchTerms = { "pes13", "pes 2013", "thirteen", "arena" };

    public HostsDiagnosticResult InspectReadOnly()
    {
        var windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
        var hostsPath = Path.Combine(windows, "System32", "drivers", "etc", "hosts");
        try
        {
            if (!File.Exists(hostsPath))
                return new HostsDiagnosticResult(false, 0, "Hosts file does not exist at the expected Windows path.");

            var matches = File.ReadLines(hostsPath)
                .Select(line => line.Trim())
                .Where(line => line.Length > 0 && !line.StartsWith("#", StringComparison.Ordinal))
                .Where(line => SearchTerms.Any(term => line.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0))
                .ToArray();

            return new HostsDiagnosticResult(true, matches.Length, null);
        }
        catch (Exception ex)
        {
            LoggingService.Log(ex, "HostsDiagnosticService.InspectReadOnly");
            return new HostsDiagnosticResult(false, 0, ex.Message);
        }
    }
}
