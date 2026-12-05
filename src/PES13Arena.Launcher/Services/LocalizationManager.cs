using System.Windows;

namespace PES13Arena.Launcher.Services;

public static class LocalizationManager
{
    public static void Apply(string language)
    {
        var file = string.Equals(language, "English", StringComparison.OrdinalIgnoreCase) ? "English.xaml" : "Dari.xaml";
        var dictionaries = Application.Current.Resources.MergedDictionaries;
        var index = -1;
        for (var i = 0; i < dictionaries.Count; i++)
        {
            var source = dictionaries[i].Source?.OriginalString ?? string.Empty;
            if (source.IndexOf("Assets/Localization/", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                index = i;
                break;
            }
        }

        var dictionary = new ResourceDictionary { Source = new Uri("/PES13Arena.Launcher;component/Assets/Localization/" + file, UriKind.Relative) };
        if (index >= 0) dictionaries[index] = dictionary;
        else dictionaries.Insert(1, dictionary);
    }
}
