// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Appearance;
#else
using CrissCross.Avalonia.UI.Appearance;
#endif
using static CrissCross.Avalonia.UI.Tests.AvaloniaButtonAppearanceFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>GelButton</c>.</summary>
public sealed class GelButtonTests
{
    /// <summary>Verifies gel controls use contrasting text for each accent palette.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task GelButtons_UseThemeAwareAccentForeground()
    {
        const double StandardDisabledOpacity = 0.5;
        var gel = new Controls.GelButton { Content = "Operate" };
        var repeat = new Controls.GelRepeatButton { Content = "Repeat" };
        var toggle = new Controls.GelToggleButton { Content = "Toggle" };
        var window = new Window { Content = new StackPanel { Children = { gel, repeat, toggle } } };
        try
        {
            window.Show();
            foreach (var variant in new[] { ThemeVariant.Light, ThemeVariant.Dark, ApplicationThemeManager.HighContrastThemeVariant })
            {
                window.RequestedThemeVariant = variant;
                window.UpdateLayout();
                var expected = ResolveColor("AccentButtonForeground", variant);
                await Assert.That(GetBrushColor(gel.Foreground)).IsEqualTo(expected);
                await Assert.That(GetBrushColor(gel.MouseOverForeground)).IsEqualTo(expected);
                await Assert.That(GetBrushColor(gel.PressedForeground)).IsEqualTo(expected);
                await Assert.That(GetBrushColor(repeat.Foreground)).IsEqualTo(expected);
                await Assert.That(GetBrushColor(toggle.Foreground)).IsEqualTo(expected);
                gel.IsEnabled = false;
                repeat.IsEnabled = false;
                toggle.IsEnabled = false;
                var expectedOpacity = variant == ApplicationThemeManager.HighContrastThemeVariant ? 1 : StandardDisabledOpacity;
                await Assert.That(gel.Opacity).IsEqualTo(expectedOpacity);
                await Assert.That(repeat.Opacity).IsEqualTo(expectedOpacity);
                await Assert.That(toggle.Opacity).IsEqualTo(expectedOpacity);
                gel.IsEnabled = true;
                repeat.IsEnabled = true;
                toggle.IsEnabled = true;
            }
        }
        finally
        {
            window.Close();
        }
    }
}
