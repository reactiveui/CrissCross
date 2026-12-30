// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Platform;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Appearance;
#else
using CrissCross.Avalonia.UI.Appearance;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the theme of the operating system is found and sorted into light, dark and high contrast.</summary>
public sealed class SystemThemeManagerTests
{
    /// <summary>Checks every detected theme is in exactly one group, and an unknown one is in none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EveryTheme_IsInOneGroup()
    {
        foreach (var theme in Enum.GetValues<SystemTheme>())
        {
            var groups = Convert.ToInt32(SystemThemeManager.IsLight(theme)) + Convert.ToInt32(SystemThemeManager.IsDark(theme)) + Convert.ToInt32(SystemThemeManager.IsHighContrast(theme));
            await Assert.That(groups).IsEqualTo(theme is SystemTheme.Unknown or SystemTheme.Custom ? 0 : 1);
        }
    }

    /// <summary>Checks the light or dark variant and the contrast preference decide the theme.</summary>
    /// <param name="variant">The variant.</param>
    /// <param name="contrast">The contrast preference.</param>
    /// <param name="expected">The theme.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(PlatformThemeVariant.Light, ColorContrastPreference.NoPreference, SystemTheme.Light)]
    [Arguments(PlatformThemeVariant.Dark, ColorContrastPreference.NoPreference, SystemTheme.Dark)]
    [Arguments(PlatformThemeVariant.Light, ColorContrastPreference.High, SystemTheme.HCWhite)]
    [Arguments(PlatformThemeVariant.Dark, ColorContrastPreference.High, SystemTheme.HCBlack)]
    public async Task PlatformValues_DecideTheTheme(PlatformThemeVariant variant, ColorContrastPreference contrast, SystemTheme expected) =>
        await Assert.That(SystemThemeManager.FromPlatformValues(new() { ThemeVariant = variant, ContrastPreference = contrast })).IsEqualTo(expected);
}
