using System.Windows;

namespace PES13Arena.Launcher.Services;

public static class ResourceText
{
    public static string Get(string key)
    {
        try
        {
            var resources = Application.Current?.Resources;
            if (resources is null) return key;
            if (resources.Contains(key)) return resources[key]?.ToString() ?? key;
            for (var i = resources.MergedDictionaries.Count - 1; i >= 0; i--)
            {
                var dictionary = resources.MergedDictionaries[i];
                if (dictionary.Contains(key)) return dictionary[key]?.ToString() ?? key;
            }
            return key;
        }
        catch
        {
            return key;
        }
    }
}
