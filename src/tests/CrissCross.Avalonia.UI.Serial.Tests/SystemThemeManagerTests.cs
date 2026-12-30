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
    /// <summary>Checks there is a light theme to give before there is an application to ask.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    public async Task WithoutPlatformSettings_TheThemeIsLight()
    {
        try
        {
            SystemThemeManager.Update(null);
            var theme = SystemThemeManager.FromPlatformValues(null);
            await Assert.That(theme).IsEqualTo(SystemTheme.Light);
            await Assert.That(SystemThemeManager.GetPlatformSettings(null)).IsNull();
        }
        finally
        {
            SystemThemeManager.UpdateSystemThemeCache();
        }
    }

    /// <summary>Checks a theme stored while there were no settings to watch is read again once the application has them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    public async Task ThemeStoredWithoutSettings_IsReadAgainFromTheApplication()
    {
        var settings = global::Avalonia.Application.Current!.PlatformSettings!;
        SystemThemeManager.Update(null);
        SystemThemeManager.OnColorValuesChanged(null, new() { ThemeVariant = PlatformThemeVariant.Dark, ContrastPreference = ColorContrastPreference.High });

        await Assert.That(SystemThemeManager.GetSystemTheme()).IsEqualTo(SystemThemeManager.FromPlatformValues(settings.GetColorValues()));
    }

    /// <summary>Checks the stored theme follows a change the platform reports, and is read from the platform again on request.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    public async Task StoredTheme_FollowsAReportedChange()
    {
        var settings = global::Avalonia.Application.Current!.PlatformSettings!;
        SystemThemeManager.UpdateSystemThemeCache();
        var detected = SystemThemeManager.GetSystemTheme();
        await Assert.That(detected).IsEqualTo(SystemThemeManager.FromPlatformValues(settings.GetColorValues()));

        SystemThemeManager.OnColorValuesChanged(settings, new() { ThemeVariant = PlatformThemeVariant.Dark, ContrastPreference = ColorContrastPreference.High });
        using (Assert.Multiple())
        {
            await Assert.That(SystemThemeManager.GetSystemTheme()).IsEqualTo(SystemTheme.HCBlack);
            await Assert.That(SystemThemeManager.IsHighContrast()).IsTrue();
            await Assert.That(SystemThemeManager.IsDark()).IsFalse();
            await Assert.That(SystemThemeManager.IsLight()).IsFalse();
        }

        SystemThemeManager.UpdateSystemThemeCache();
        await Assert.That(SystemThemeManager.GetSystemTheme()).IsEqualTo(detected);
    }
}
