// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Appearance;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Appearance;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks which application theme a Windows theme stands for.</summary>
public sealed partial class ThemeServiceTests
{
    /// <summary>The theme service reports unknown for a theme that it does not know.</summary>
    /// <param name="systemTheme">The Windows theme.</param>
    /// <param name="expected">The application theme.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(SystemTheme.Light, ApplicationTheme.Light)]
    [Arguments(SystemTheme.Sunrise, ApplicationTheme.Light)]
    [Arguments(SystemTheme.Flow, ApplicationTheme.Light)]
    [Arguments(SystemTheme.Dark, ApplicationTheme.Dark)]
    [Arguments(SystemTheme.Glow, ApplicationTheme.Dark)]
    [Arguments(SystemTheme.CapturedMotion, ApplicationTheme.Dark)]
    [Arguments(SystemTheme.HCBlack, ApplicationTheme.HighContrast)]
    [Arguments(SystemTheme.HC1, ApplicationTheme.HighContrast)]
    [Arguments(SystemTheme.HC2, ApplicationTheme.HighContrast)]
    [Arguments(SystemTheme.HCWhite, ApplicationTheme.HighContrast)]
    [Arguments(SystemTheme.Unknown, ApplicationTheme.Unknown)]
    [Arguments((SystemTheme)int.MaxValue, ApplicationTheme.Unknown)]
    public async Task ToApplicationTheme_FollowsTheFamilyOfTheTheme(SystemTheme systemTheme, ApplicationTheme expected) =>
        await Assert.That(ThemeService.ToApplicationTheme(systemTheme)).IsEqualTo(expected);

    /// <summary>The theme manager counts a theme that it does not know as light.</summary>
    /// <param name="systemTheme">The Windows theme.</param>
    /// <param name="expected">The application theme.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(SystemTheme.Light, ApplicationTheme.Light)]
    [Arguments(SystemTheme.Sunrise, ApplicationTheme.Light)]
    [Arguments(SystemTheme.Flow, ApplicationTheme.Light)]
    [Arguments(SystemTheme.Dark, ApplicationTheme.Dark)]
    [Arguments(SystemTheme.Glow, ApplicationTheme.Dark)]
    [Arguments(SystemTheme.CapturedMotion, ApplicationTheme.Dark)]
    [Arguments(SystemTheme.HCBlack, ApplicationTheme.HighContrast)]
    [Arguments(SystemTheme.HC1, ApplicationTheme.HighContrast)]
    [Arguments(SystemTheme.HC2, ApplicationTheme.HighContrast)]
    [Arguments(SystemTheme.HCWhite, ApplicationTheme.HighContrast)]
    [Arguments(SystemTheme.Unknown, ApplicationTheme.Light)]
    public async Task GetApplicationTheme_CountsUnknownAsLight(SystemTheme systemTheme, ApplicationTheme expected) =>
        await Assert.That(ApplicationThemeManager.GetApplicationTheme(systemTheme)).IsEqualTo(expected);
}
