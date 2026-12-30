// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Markup;
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Markup;
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks which dictionaries a theme change replaces.</summary>
public sealed partial class ThemesDictionaryTests
{
    /// <summary>The key of the dark dictionary.</summary>
    private const string DarkKey = "Default";

    /// <summary>A change between normal themes keeps the dictionaries, and an unknown theme changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Theme_BetweenNormalThemes_KeepsTheDictionaries()
    {
        var themes = new ThemesDictionary { Theme = ApplicationTheme.Light };
        var dark = themes.ThemeDictionaries[DarkKey];

        themes.Theme = ApplicationTheme.Dark;
        themes.Theme = ApplicationTheme.Unknown;

        await Assert.That(themes.ThemeDictionaries[DarkKey]).IsSameReferenceAs(dark);
        await Assert.That(themes.Theme).IsEqualTo(ApplicationTheme.Dark);
    }

    /// <summary>Entering and leaving high contrast loads the files of the new theme.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Theme_EnteringAndLeavingHighContrast_Reloads()
    {
        var themes = new ThemesDictionary { Theme = ApplicationTheme.Dark };
        var normal = Source(themes);

        themes.Theme = ApplicationTheme.HighContrast;
        var contrast = Source(themes);
        themes.Theme = ApplicationTheme.Light;
        var left = Source(themes);

        await Assert.That(contrast).Contains("HC");
        await Assert.That(normal).DoesNotContain("HC");
        await Assert.That(left).IsEqualTo(normal);
    }

    /// <summary>Gets the file that the dark theme of a dictionary comes from.</summary>
    /// <param name="themes">The dictionary.</param>
    /// <returns>The address of the file.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static string Source(ThemesDictionary themes) =>
        ((ResourceDictionary)themes.ThemeDictionaries[DarkKey]).MergedDictionaries[0].Source.ToString();
}
