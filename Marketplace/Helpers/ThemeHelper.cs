using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Marketplace.Helpers
{
    public static class ThemeHelper
    {
        public static string CurrentTheme => Properties.Settings.Default.AppTheme;

        public static void ApplySavedTheme()
        {
            SetTheme(string.IsNullOrEmpty(CurrentTheme) ? "Light" : CurrentTheme);
        }

        public static void ToggleTheme()
        {
            string nextTheme = CurrentTheme == "Dark" ? "Light" : "Dark";
            SetTheme(nextTheme);
        }

        public static void SetTheme(string themeName)
        {
            string uriPath = themeName == "Dark"
                ? "Styles/DarkTheme.xaml"
                : "Styles/LightTheme.xaml";

            var newThemeDict = new ResourceDictionary { Source = new Uri(uriPath, UriKind.Relative) };

            var existingTheme = Application.Current.Resources.MergedDictionaries
                .FirstOrDefault(d => d.Source != null &&
                                    (d.Source.OriginalString.Contains("LightTheme.xaml") ||
                                     d.Source.OriginalString.Contains("DarkTheme.xaml")));

            if (existingTheme != null)
            {
                Application.Current.Resources.MergedDictionaries.Remove(existingTheme);
            }

            Application.Current.Resources.MergedDictionaries.Insert(0, newThemeDict);

            Properties.Settings.Default.AppTheme = themeName;
            Properties.Settings.Default.Save();
        }
    }
}
