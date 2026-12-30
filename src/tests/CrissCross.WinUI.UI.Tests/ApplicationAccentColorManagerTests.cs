// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Appearance;
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Appearance;
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>ApplicationAccentColorManager</c>.</summary>
public sealed class ApplicationAccentColorManagerTests
{
    /// <summary>Each accent color changes the resources and the brushes, and a brush is kept while its color stays.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Accents_ChangeTheColorsAndBrushes()
    {
        var earlier = ApplicationAccentColorManager.SystemAccent;
        var dim = Color.FromArgb(0xFF, 0x10, 0x20, 0x30);
        var bright = Color.FromArgb(0xFF, 0xFF, 0xF0, 0xE0);
        ApplicationAccentColorManager.Apply(dim);
        var kept = ReferenceEquals(ApplicationAccentColorManager.SystemAccentBrush, ApplicationAccentColorManager.SystemAccentBrush);
        var light = (Color)UiApplication.Current.Resources["TextOnAccentFillColorPrimary"];
        ApplicationAccentColorManager.Apply(bright, ApplicationTheme.Dark, true);
        var dark = (Color)UiApplication.Current.Resources["TextOnAccentFillColorPrimary"];
        ApplicationAccentColorManager.Apply(dim, dim, bright, dim);
        var four = $"{ApplicationAccentColorManager.PrimaryAccent == dim} {ApplicationAccentColorManager.SecondaryAccent == bright} {ApplicationAccentColorManager.TertiaryAccent == dim}";
        var brushes = ApplicationAccentColorManager.PrimaryAccentBrush is not null
            && ApplicationAccentColorManager.SecondaryAccentBrush is not null
            && ApplicationAccentColorManager.TertiaryAccentBrush is not null;
        ApplicationAccentColorManager.ApplySystemAccent();
        var system = ApplicationAccentColorManager.SystemAccent == ApplicationAccentColorManager.GetColorizationColor();
        ApplicationAccentColorManager.Apply(earlier);
        var seen = ($"{kept} {light.R} {dark.R} {four} {brushes} {system}");

        await Assert.That(seen).IsEqualTo("True 255 0 True True True True True");
    }
}
