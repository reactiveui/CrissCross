// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiHighContrastThemeFixtures;
using static CrissCross.Maui.UI.Tests.MauiThemeDictionaries;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>CrissCrossMauiUi</c>.</summary>
[TUnit.Core.Executors.TestExecutor<MauiApplicationTestExecutor>]
public sealed class CrissCrossMauiUiTests
{
    /// <summary>Verifies a System theme snapshot can use a Dark fallback when no application is available.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task UseCrissCrossMauiUiResources_SystemThemeStateUsesDarkFallbackWhenHeadless()
    {
        Application.Current = null;

        var resources = new ResourceDictionary();
        var systemDark = new ThemePreferenceState(ThemeChoice.System, ThemeChoice.Dark, supportsHighContrast: true);

        _ = resources.UseCrissCrossMauiUiResources(systemDark);

        await Assert.That(CountDictionaries<CrissCrossMauiUi>(resources)).IsEqualTo(1);
        await Assert.That(CountDictionaries<CrissCrossMauiDarkTheme>(resources)).IsEqualTo(1);
        await Assert.That(CountDictionaries<CrissCrossMauiLightTheme>(resources)).IsEqualTo(0);
        await Assert.That(CountDictionaries<CrissCrossMauiHighContrastTheme>(resources)).IsEqualTo(0);
    }

    /// <summary>Verifies the default and System-choice paths follow runtime requested-theme changes.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task UseCrissCrossMauiUiResources_SystemPathsFollowRequestedThemeChanges()
    {
        var application = new Application { UserAppTheme = AppTheme.Dark };
        var systemChoiceResources = new ResourceDictionary();
        Application.SetCurrentApplication(application);

        _ = application.Resources.UseCrissCrossMauiUiResources();
        _ = systemChoiceResources.UseCrissCrossMauiUiResources(ThemeChoice.System);

        await AssertHasTheme<CrissCrossMauiDarkTheme>(application.Resources);
        await AssertHasTheme<CrissCrossMauiDarkTheme>(systemChoiceResources);

        application.UserAppTheme = AppTheme.Light;

        await AssertHasTheme<CrissCrossMauiLightTheme>(application.Resources);
        await AssertHasTheme<CrissCrossMauiLightTheme>(systemChoiceResources);
    }

    /// <summary>Verifies explicit high contrast remains fixed after runtime requested-theme changes.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task UseCrissCrossMauiUiResources_ExplicitHighContrastIgnoresRequestedThemeChanges()
    {
        var application = new Application { UserAppTheme = AppTheme.Light };
        Application.SetCurrentApplication(application);

        _ = application.Resources.UseCrissCrossMauiUiResources();
        _ = application.Resources.UseCrissCrossMauiUiResources(ThemeChoice.HighContrast);

        await AssertHasTheme<CrissCrossMauiHighContrastTheme>(application.Resources);

        application.UserAppTheme = AppTheme.Dark;

        await AssertHasTheme<CrissCrossMauiHighContrastTheme>(application.Resources);
    }
}
