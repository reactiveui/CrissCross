// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
using Avalonia.Styling;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Appearance;
#else
using CrissCross.Avalonia.UI.Appearance;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ApplicationThemeManager</c>.</summary>
public sealed partial class ApplicationThemeManagerPropertyTests
{
    /// <summary>Checks an accent colour set is kept and announced with the theme.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task SetAccentColorAndApplySystemTheme_AnnounceTheColourAndTheme() =>
        await Assert.That(static () => Gen.UInt.Sample(
            static raw =>
            {
                var colour = Color.FromUInt32(raw);
                var before = ApplicationThemeManager.AccentColor;
                ThemeChangedEventArgs? heard = null;
                void Hear(object? _, ThemeChangedEventArgs args) => heard = args;
                ApplicationThemeManager.Changed += Hear;
                try
                {
                    ApplicationThemeManager.SetAccentColor(colour);
                    var announced = heard is not null && heard.AccentColor == colour && ApplicationThemeManager.AccentColor == colour;
                    ApplicationThemeManager.ApplySystemTheme();
                    return announced && Enum.IsDefined(heard!.CurrentTheme);
                }
                finally
                {
                    ApplicationThemeManager.Changed -= Hear;
                    ApplicationThemeManager.SetAccentColor(before);
                }
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks the high contrast variant builds on the dark one.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task HighContrastThemeVariant_InheritsTheDarkTheme() =>
        await Assert.That(ApplicationThemeManager.HighContrastThemeVariant.InheritVariant).IsEqualTo(ThemeVariant.Dark);
}
