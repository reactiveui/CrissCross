// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Markup;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Markup;
#else
namespace CrissCross.WPF.UI.Markup;
#endif

/// <summary>Loads the built-in resources for a light, dark or high-contrast WPF theme.</summary>
/// <example>
/// <code lang="xml">
/// &lt;Application
///     xmlns:ui="https://github.com/reactivemarbles/CrissCross.ui"&gt;
///     &lt;Application.Resources&gt;
///         &lt;ResourceDictionary&gt;
///             &lt;ResourceDictionary.MergedDictionaries&gt;
///                 &lt;ui:ThemesDictionary Theme = "Dark" /&gt;
///             &lt;/ResourceDictionary.MergedDictionaries&gt;
///         &lt;/ResourceDictionary&gt;
///     &lt;/Application.Resources&gt;
/// &lt;/Application&gt;
/// </code>
/// </example>
[Localizability(LocalizationCategory.Ignore)]
[Ambient]
[UsableDuringInitialization(true)]
[DebuggerDisplay("{ToString(),nq}")]
public class ThemesDictionary : ResourceDictionary
{
    /// <summary>Initializes a new instance of the <see cref="ThemesDictionary"/> class.</summary>
    public ThemesDictionary() => SetSourceBasedOnSelectedTheme(GetSystemApplicationTheme());

    /// <summary>Gets or sets the application theme.</summary>
    /// <remarks>Reading this property reports the Windows theme. Setting it loads resources for the requested theme.</remarks>
    public ApplicationTheme Theme
    {
        get => GetSystemApplicationTheme();
        set => SetSourceBasedOnSelectedTheme(value);
    }

    /// <summary>Maps the current Windows theme to a packaged application theme.</summary>
    /// <returns>The dark or high-contrast theme when Windows uses one; otherwise, the light theme.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ApplicationTheme GetSystemApplicationTheme() =>
        ThemeRules.ToApplicationTheme(ApplicationThemeManager.GetSystemTheme());

    /// <summary>Sets the resource dictionary source to the requested packaged theme.</summary>
    /// <param name="selectedApplicationTheme">The requested theme, or <see langword="null"/> to use the light theme.</param>
    private void SetSourceBasedOnSelectedTheme(ApplicationTheme? selectedApplicationTheme)
    {
        var themeName = ThemeRules.ThemeName(
            selectedApplicationTheme,
            SystemThemeManager.GetCachedSystemTheme(),
            "HCBlack");

        Source = new($"{ApplicationThemeManager.ThemesDictionaryPath}{themeName}.xaml", UriKind.Absolute);
    }
}
