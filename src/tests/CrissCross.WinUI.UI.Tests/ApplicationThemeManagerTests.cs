// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Markup;
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Markup;
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks that <see cref="ApplicationThemeManager"/> changes the resources of the application.</summary>
public sealed partial class ApplicationThemeManagerTests
{
    /// <summary>The key of the accent color.</summary>
    private const string AccentColorKey = "SystemAccentColor";

    /// <summary>The key of a brush with the accent color.</summary>
    private const string AccentBrushKey = "SystemAccentColorBrush";

    /// <summary>A theme can be applied together with the accent color of Windows.</summary>
    /// <param name="theme">The theme.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(ApplicationTheme.Light)]
    [Arguments(ApplicationTheme.Dark)]
    [Arguments(ApplicationTheme.HighContrast)]
    public async Task Apply_LoadsTheTheme(ApplicationTheme theme)
    {
        var applied = ApplicationTheme.Unknown;
        var previous = ApplicationThemeManager.GetAppTheme();
        try
        {
            ApplicationThemeManager.Apply(theme);
            applied = FindThemes().Theme;
        }
        finally
        {
            ApplicationThemeManager.Apply(previous);
        }

        _ = Task.CompletedTask;

        await Assert.That(applied).IsEqualTo(theme);
    }

    /// <summary>A new accent color reaches the colors and the brushes of the light and the dark theme.</summary>
    /// <param name="key">The WinUI key of the theme.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("Default")]
    [Arguments("Light")]
    public async Task Apply_ChangesTheAccent(string key)
    {
        var accent = Color.FromArgb(byte.MaxValue, 0, 0, byte.MaxValue);
        var color = default(Color);
        var brush = default(Color);
        var previous = ApplicationAccentColorManager.SystemAccent;
        try
        {
            ApplicationAccentColorManager.Apply(accent, ApplicationThemeManager.GetAppTheme());
            var theme = (ResourceDictionary)FindThemes().ThemeDictionaries[key];
            color = (Color)theme[AccentColorKey];
            brush = ((SolidColorBrush)theme[AccentBrushKey]).Color;
        }
        finally
        {
            ApplicationAccentColorManager.Apply(previous, ApplicationThemeManager.GetAppTheme());
        }

        _ = Task.CompletedTask;

        await Assert.That(color).IsEqualTo(accent);
        await Assert.That(brush).IsEqualTo(accent);
    }

    /// <summary>A forced high contrast theme reaches the controls, and the next theme removes it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Apply_ShowsHighContrastInControls()
    {
        var before = default(Color);
        var highContrast = default(Color);
        var expected = default(Color);
        var after = default(Color);
        var previous = ApplicationThemeManager.GetAppTheme();
        try
        {
            ApplicationThemeManager.Apply(ApplicationTheme.Dark);
            before = await ReadButtonColor();
            ApplicationThemeManager.Apply(ApplicationTheme.HighContrast);
            highContrast = await ReadButtonColor();
            expected = ((SolidColorBrush)((ResourceDictionary)FindThemes().ThemeDictionaries["HighContrast"])["ButtonBackground"]).Color;
            ApplicationThemeManager.Apply(ApplicationTheme.Dark);
            after = await ReadButtonColor();
        }
        finally
        {
            ApplicationThemeManager.Apply(previous);
        }

        await Assert.That(highContrast).IsEqualTo(expected);
        await Assert.That(before).IsNotEqualTo(expected);
        await Assert.That(after).IsEqualTo(before);
    }

    /// <summary>Themes are applied to elements and reported, and an unknown theme changes nothing.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Themes_AreAppliedAndCompared()
    {
        var seen = string.Empty;
        var element = new Grid();
        var previous = ApplicationThemeManager.GetAppTheme();
        await TestWindow.Show(element, () =>
        {
            List<ApplicationTheme> changes = [];
            EventHandler<ThemeChangedEventArgs> onChanged = (_, args) => changes.Add(args.CurrentApplicationTheme);
            ApplicationThemeManager.Changed += onChanged;
            try
            {
                ApplicationThemeManager.Apply(ApplicationTheme.HighContrast);
                var contrast = ApplicationThemeManager.IsHighContrast();
                ApplicationThemeManager.Apply(ApplicationTheme.Dark, WindowBackdropType.None);
                ApplicationThemeManager.Apply(element);
                ApplicationThemeManager.Apply(element);
                var dark = element.RequestedTheme;
                ApplicationThemeManager.Apply(ApplicationTheme.Light, WindowBackdropType.Mica, false);
                ApplicationThemeManager.Apply(element);
                ApplicationThemeManager.Apply((FrameworkElement?)null);
                ApplicationThemeManager.Apply(ApplicationTheme.Unknown);
                var unknown = ApplicationThemeManager.GetAppTheme();
                ApplicationThemeManager.ApplySystemTheme();
                var follows = ApplicationThemeManager.IsAppMatchesSystem();
                var one = ApplicationThemeManager.IsMatchedDark() ^ ApplicationThemeManager.IsMatchedLight();
                seen = $"{contrast} {dark} {element.RequestedTheme} {unknown} {follows} {one || ApplicationThemeManager.IsHighContrast()} {changes.Count >= 3}";
            }
            finally
            {
                ApplicationThemeManager.Changed -= onChanged;
                ApplicationThemeManager.Apply(previous);
            }
        });

        await Assert.That(seen).IsEqualTo("True Dark Light Light True True True");
    }

    /// <summary>Shows a button in the dark theme and reads its background.</summary>
    /// <returns>The color.</returns>
    private static async Task<Color> ReadButtonColor()
    {
        var color = default(Color);
        var button = new Button { Content = "Text", RequestedTheme = ElementTheme.Dark };
        await TestWindow.Show(button, () => color = ((SolidColorBrush)button.Background).Color);
        return color;
    }

    /// <summary>Finds the theme dictionary of the application.</summary>
    /// <returns>The dictionary.</returns>
    /// <exception cref="InvalidOperationException">The application has no theme dictionary.</exception>
    private static ThemesDictionary FindThemes()
    {
        foreach (var dictionary in Application.Current.Resources.MergedDictionaries)
        {
            if (dictionary is ThemesDictionary themes)
            {
                return themes;
            }
        }

        throw new InvalidOperationException("The application has no theme dictionary.");
    }
}
