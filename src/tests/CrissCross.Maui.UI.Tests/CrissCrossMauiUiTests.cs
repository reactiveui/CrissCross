// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiHighContrastThemeFixtures;
using static CrissCross.Maui.UI.Tests.MauiThemeDictionaries;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>CrissCrossMauiUi</c>.</summary>
public sealed partial class CrissCrossMauiUiTests
{
    /// <summary>Verifies high contrast can be activated and removed through the MAUI resource extension.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task UseCrissCrossMauiUiResources_HighContrastTogglesOverrideDictionary()
    {
        var resources = new ResourceDictionary();
        var highContrast = new ThemePreferenceState(ThemeChoice.HighContrast, ThemeChoice.Light, supportsHighContrast: true);

        _ = resources.UseCrissCrossMauiUiResources(highContrast);
        _ = resources.UseCrissCrossMauiUiResources(highContrast);

        await Assert.That(CountDictionaries<CrissCrossMauiUi>(resources)).IsEqualTo(1);
        await Assert.That(CountDictionaries<CrissCrossMauiHighContrastTheme>(resources)).IsEqualTo(1);
        await Assert.That(CountDictionaries<CrissCrossMauiLightTheme>(resources)).IsEqualTo(0);

        _ = resources.UseCrissCrossMauiUiResources(ThemeChoice.Dark);

        await Assert.That(CountDictionaries<CrissCrossMauiUi>(resources)).IsEqualTo(1);
        await Assert.That(CountDictionaries<CrissCrossMauiHighContrastTheme>(resources)).IsEqualTo(0);
        await Assert.That(CountDictionaries<CrissCrossMauiDarkTheme>(resources)).IsEqualTo(1);
    }

    /// <summary>Verifies MAUI control styles consume dynamic semantic tokens that high contrast can override.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ControlsStyles_UseDynamicSemanticTokensForHighContrastOverride()
    {
        var styles = await File.ReadAllTextAsync(GetMauiStylePath("Controls.xaml"));

        await Assert.That(styles).DoesNotContain("AppThemeBinding");
        await Assert.That(styles).Contains("{DynamicResource CrissCrossAccentColor}");
        await Assert.That(styles).Contains("{DynamicResource CrissCrossSurfaceColor}");
        await Assert.That(styles).Contains("{DynamicResource CrissCrossSuccessColor}");
        await Assert.That(styles).Contains("{DynamicResource CrissCrossDangerColor}");
        await Assert.That(styles).Contains("{DynamicResource CrissCrossCautionColor}");
        await Assert.That(styles).Contains("{DynamicResource CrissCrossNeutralSurfaceColor}");
    }

    /// <summary>Verifies high contrast defines every active MAUI semantic token with readable foregrounds.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task HighContrastTheme_OverridesAllActiveSemanticTokensAndKeepsTextReadable()
    {
        var lightColors = ReadColorResources(GetMauiStylePath("Light.xaml"));
        var darkColors = ReadColorResources(GetMauiStylePath("Dark.xaml"));
        var highContrastColors = ReadColorResources(GetMauiStylePath("HighContrast.xaml"));

        await Assert.That(GetMissingKeys(lightColors.Keys, highContrastColors.Keys)).IsEmpty();
        await Assert.That(GetMissingKeys(darkColors.Keys, highContrastColors.Keys)).IsEmpty();
        await Assert.That(GetContrast(highContrastColors["CrissCrossTextColor"], highContrastColors["CrissCrossSurfaceColor"]))
            .IsGreaterThanOrEqualTo(PrimaryTextMinimumContrast);
        await Assert.That(GetContrast(highContrastColors["CrissCrossAccentTextColor"], highContrastColors["CrissCrossAccentColor"]))
            .IsGreaterThanOrEqualTo(PrimaryTextMinimumContrast);
    }
}
