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

/// <summary>Tests for <c>Button</c>.</summary>
public sealed class ButtonTests
{
    /// <summary>Verifies every public appearance uses its intended palette across theme changes.</summary>
    /// <param name="appearance">The requested button appearance.</param>
    /// <param name="backgroundKey">The semantic background key or literal color.</param>
    /// <returns>The asynchronous test operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(Controls.ControlAppearance.Primary, "AccentButtonBackground")]
    [Arguments(Controls.ControlAppearance.Secondary, "ButtonBackground")]
    [Arguments(Controls.ControlAppearance.Info, "SystemFillColorAttention")]
    [Arguments(Controls.ControlAppearance.Success, "SystemFillColorSuccessBrush")]
    [Arguments(Controls.ControlAppearance.Caution, "SystemFillColorCautionBrush")]
    [Arguments(Controls.ControlAppearance.Danger, "SystemFillColorCriticalBrush")]
    [Arguments(Controls.ControlAppearance.Dark, "Black")]
    [Arguments(Controls.ControlAppearance.Light, "White")]
    [Arguments(Controls.ControlAppearance.Transparent, "Transparent")]
    public async Task AppearanceAndInteraction_UseConfiguredBrushes(Controls.ControlAppearance appearance, string backgroundKey)
    {
        var button = new InteractionButton { Content = "Operate", Appearance = appearance };
        var window = new Window { Content = button };
        try
        {
            window.Show();
            foreach (var variant in new[] { ThemeVariant.Light, ThemeVariant.Dark, ApplicationThemeManager.HighContrastThemeVariant })
            {
                window.RequestedThemeVariant = variant;
                window.UpdateLayout();
                var expected = ResolveColor(backgroundKey, variant);
                await Assert.That(GetBrushColor(button.Background)).IsEqualTo(expected);
                var border = GetRootBorder(button);
                await Assert.That(GetBrushColor(border.Background)).IsEqualTo(expected);

                button.MouseOverBackground = Brushes.Magenta;
                button.MouseOverForeground = Brushes.White;
                button.PressedBackground = Brushes.Cyan;
                button.PressedForeground = Brushes.Black;
                button.SetInteractionState(true, false);
                await Assert.That(GetBrushColor(border.Background)).IsEqualTo(Colors.Magenta);
                await Assert.That(GetBrushColor(button.Foreground)).IsEqualTo(Colors.White);
                button.SetInteractionState(true, true);
                await Assert.That(GetBrushColor(border.Background)).IsEqualTo(Colors.Cyan);
                await Assert.That(GetBrushColor(button.Foreground)).IsEqualTo(Colors.Black);
                button.IsEnabled = false;
                await Assert.That(GetBrushColor(border.Background)).IsEqualTo(ResolveColor("ButtonBackgroundDisabled", variant));
                button.IsEnabled = true;
                button.SetInteractionState(false, false);
                await Assert.That(GetBrushColor(border.Background)).IsEqualTo(expected);
            }
        }
        finally
        {
            window.Close();
        }
    }
}
