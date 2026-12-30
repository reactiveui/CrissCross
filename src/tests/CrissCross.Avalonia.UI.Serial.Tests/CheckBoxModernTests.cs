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

/// <summary>Tests for <c>CheckBoxModern</c>.</summary>
public sealed class CheckBoxModernTests
{
    /// <summary>Verifies modern checkbox selection glyphs contrast with their accent background.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ModernCheckBox_UsesThemeAwareSelectionGlyphs()
    {
        const double StandardDisabledOpacity = 0.5;
        const int SelectionGlyphCount = 2;
        var checkBox = new Controls.CheckBoxModern { Content = "Selected", IsChecked = true, IsThreeState = true };
        var window = new Window { Content = checkBox };
        try
        {
            window.Show();
            foreach (var variant in new[] { ThemeVariant.Light, ThemeVariant.Dark, ApplicationThemeManager.HighContrastThemeVariant })
            {
                window.RequestedThemeVariant = variant;
                window.UpdateLayout();
                var glyphCount = 0;
                var expected = ResolveColor("AccentButtonForeground", variant);
                foreach (var descendant in checkBox.GetVisualDescendants())
                {
                    if (descendant is PathIcon { Name: "CheckGlyph" } checkGlyph)
                    {
                        await Assert.That(GetBrushColor(checkGlyph.Foreground)).IsEqualTo(expected);
                        glyphCount++;
                    }
                    else if (descendant is Border { Name: "IndeterminateGlyph" } indeterminateGlyph)
                    {
                        await Assert.That(GetBrushColor(indeterminateGlyph.Background)).IsEqualTo(expected);
                        glyphCount++;
                    }
                }

                await Assert.That(glyphCount).IsEqualTo(SelectionGlyphCount);
                checkBox.IsEnabled = false;
                var expectedOpacity = variant == ApplicationThemeManager.HighContrastThemeVariant ? 1 : StandardDisabledOpacity;
                await Assert.That(checkBox.Opacity).IsEqualTo(expectedOpacity);
                checkBox.IsEnabled = true;
            }
        }
        finally
        {
            window.Close();
        }
    }
}
