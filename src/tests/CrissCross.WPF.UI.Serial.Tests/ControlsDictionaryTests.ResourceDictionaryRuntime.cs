// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Markup;
#else
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Markup;
#endif
using Button = System.Windows.Controls.Button;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ControlsDictionary</c>.</summary>
public sealed class ControlsDictionaryTests
{
#if REACTIVELIST_REACTIVE
    /// <summary>The controls dictionary pack URI component.</summary>
    private const string ControlsAssembly = "CrissCross.WPF.UI.Reactive;component";
#else
    /// <summary>The controls dictionary pack URI component.</summary>
    private const string ControlsAssembly = "CrissCross.WPF.UI;component";

#endif

    /// <summary>The dark-theme resource dictionary suffix.</summary>
    private const string DarkThemeSuffix = "Dark.xaml";

    /// <summary>The light-theme resource dictionary suffix.</summary>
    private const string LightThemeSuffix = "Light.xaml";

    /// <summary>The default high-contrast theme resource dictionary suffix.</summary>
    private const string HighContrastThemeSuffix = "HCBlack.xaml";

    /// <summary>Verifies the resource dictionaries load all supported theme variants.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResourceDictionaries_WhenThemeChanges_LoadResources()
    {
        var snapshot = LoadResources();
        string[] expectedThemeSuffixes = [DarkThemeSuffix, LightThemeSuffix, HighContrastThemeSuffix];

        await Assert.That(snapshot.ControlsSource).Contains(ControlsAssembly);
        foreach (var themeSuffix in expectedThemeSuffixes)
        {
            await Assert.That(ContainsSuffix(snapshot.ThemeSources, themeSuffix)).IsTrue();
        }
    }

    /// <summary>Loads resources and returns the selected pack URIs.</summary>
    /// <returns>The resource URI snapshot.</returns>
    private static ResourceSnapshot LoadResources()
    {
        ControlsDictionary controls = new();
        ThemesDictionary themes = new();
        List<string> themeSources = [];

        foreach (var theme in Enum.GetValues<ApplicationTheme>())
        {
            themes.Theme = theme;
            themeSources.Add(GetRequiredUriText(themes.Source));
        }

        return new(GetRequiredUriText(controls.Source), themeSources);
    }

    /// <summary>Determines whether a source collection contains a URI with the requested suffix.</summary>
    /// <param name="sources">The source URI collection.</param>
    /// <param name="suffix">The required URI suffix.</param>
    /// <returns><c>true</c> when a matching source exists.</returns>
    private static bool ContainsSuffix(IEnumerable<string> sources, string suffix)
    {
        foreach (var source in sources)
        {
            if (source.EndsWith(suffix, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Converts a required dictionary source URI to its string representation.</summary>
    /// <param name="source">The dictionary source URI.</param>
    /// <returns>The non-null URI text.</returns>
    private static string GetRequiredUriText(Uri? source) => source?.ToString() ?? string.Empty;

    /// <summary>Captures resource pack URIs.</summary>
    /// <param name="ControlsSource">The control dictionary URI.</param>
    /// <param name="ThemeSources">The theme dictionary URIs.</param>
    private sealed record ResourceSnapshot(string ControlsSource, IReadOnlyCollection<string> ThemeSources);
}
