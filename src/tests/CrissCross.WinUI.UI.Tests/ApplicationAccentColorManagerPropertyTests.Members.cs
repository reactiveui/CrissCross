// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Media;
#if REACTIVE_SHIM
using ApplicationAccentColorManager = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationAccentColorManager;
using UiApplication = CrissCross.Reactive.WinUI.UI.UiApplication;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ApplicationAccentColorManager = CrissCross.WinUI.UI.Appearance.ApplicationAccentColorManager;
using UiApplication = CrissCross.WinUI.UI.UiApplication;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>ApplicationAccentColorManager</c>.</summary>
public sealed class ApplicationAccentColorManagerPropertyTests
{
    /// <summary>Each accent color is the one the application resources hold, and each brush paints its accent.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PrimaryAccentAndSecondaryAccentAndTertiaryAccentAndSystemAccentBrush_MatchTheResources() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Int[0, 2],
            static (_, level) =>
            {
                KeyAccentAndBrush[] accents =
                [
                    new KeyAccentAndBrush("SystemAccentColorPrimary", ApplicationAccentColorManager.PrimaryAccent, ApplicationAccentColorManager.PrimaryAccentBrush),
                    new KeyAccentAndBrush("SystemAccentColorSecondary", ApplicationAccentColorManager.SecondaryAccent, ApplicationAccentColorManager.SecondaryAccentBrush),
                    new KeyAccentAndBrush("SystemAccentColorTertiary", ApplicationAccentColorManager.TertiaryAccent, ApplicationAccentColorManager.TertiaryAccentBrush),
                ];
                var (key, accent, brush) = accents[level];
                var held = UiApplication.Current.Resources[key] is Windows.UI.Color color ? color : Microsoft.UI.Colors.Transparent;
                return accent == held
                    && ((SolidColorBrush)brush).Color == accent
                    && ((SolidColorBrush)ApplicationAccentColorManager.SystemAccentBrush).Color == ApplicationAccentColorManager.SystemAccent;
            })).IsTrue();
}
