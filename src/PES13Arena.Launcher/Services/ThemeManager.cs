using System.Windows;

namespace PES13Arena.Launcher.Services;

public static class ThemeManager
{
    public static void Apply(string theme)
    {
        var file = string.Equals(theme, "Light", StringComparison.OrdinalIgnoreCase) ? "Light.xaml" : "Dark.xaml";
        ReplaceDictionary("/PES13Arena.Launcher;component/Assets/Themes/", file);
    }

    private static void ReplaceDictionary(string pathPrefix, string file)
    {
        var dictionaries = Application.Current.Resources.MergedDictionaries;
        var index = -1;
        for (var i = 0; i < dictionaries.Count; i++)
        {
            var source = dictionaries[i].Source?.OriginalString ?? string.Empty;
            if (source.IndexOf("Assets/Themes/", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                index = i;
                break;
            }
        }

        var dictionary = new ResourceDictionary { Source = new Uri(pathPrefix + file, UriKind.Relative) };
        if (index >= 0) dictionaries[index] = dictionary;
        else dictionaries.Insert(0, dictionary);
    }
}
