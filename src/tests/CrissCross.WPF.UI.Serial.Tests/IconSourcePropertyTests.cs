// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the icons built by <c>FontIconSource</c> and <c>SymbolIconSource</c>.</summary>
public sealed partial class IconSourcePropertyTests
{
    /// <summary>The largest generated font size.</summary>
    private const int Largest = 80;

    /// <summary>Verifies a font icon takes the values of its source.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontIconSource_BuildsAMatchingIcon()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 0, 3], Gen.Int[1, Largest], Gen.Bool, UiValues.AnyColor, Drawn.Of).Sample(
                static (glyph, size, styled, color) =>
                {
                    var source = new FontIconSource { Glyph = glyph };
                    if (styled)
                    {
                        source.FontSize = size;
                        source.FontWeight = FontWeights.Bold;
                        source.FontStyle = FontStyles.Italic;
                        source.FontFamily = new("Arial");
                        source.Foreground = new SolidColorBrush(color);
                    }

                    var icon = (FontIcon)source.CreateIconElement();
                    var plain = new FontIcon();
                    return icon.Glyph == glyph
                        && (styled
                            ? DoubleComparison.AreClose(icon.FontSize, size) && icon.FontWeight == FontWeights.Bold
                                && icon.FontStyle == FontStyles.Italic && Equals(icon.FontFamily, source.FontFamily)
                                && ReferenceEquals(icon.Foreground, source.Foreground)
                            : DoubleComparison.AreClose(icon.FontSize, plain.FontSize) && icon.FontWeight == plain.FontWeight
                                && icon.FontStyle == plain.FontStyle && Equals(icon.FontFamily, plain.FontFamily));
                },
                iter: 40,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies a symbol icon takes the values of its source.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SymbolIconSource_BuildsAMatchingIcon()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Enum<SymbolRegular>(), Gen.Int[1, Largest], Gen.Bool, Gen.Bool, UiValues.AnyColor, Drawn.Of).Sample(
                static (symbol, size, filled, styled, color) =>
                {
                    var source = new SymbolIconSource { Symbol = symbol, Filled = filled, FontSize = size };
                    if (styled)
                    {
                        source.FontWeight = FontWeights.Bold;
                        source.FontStyle = FontStyles.Italic;
                        source.Foreground = new SolidColorBrush(color);
                    }

                    var icon = (SymbolIcon)source.CreateIconElement();
                    return icon.Symbol == symbol && icon.Filled == filled && DoubleComparison.AreClose(icon.FontSize, size)
                        && (!styled || (icon.FontWeight == FontWeights.Bold && icon.FontStyle == FontStyles.Italic
                            && ReferenceEquals(icon.Foreground, source.Foreground)));
                },
                iter: 40,
                threads: 1);
            return true;
        }
    }
}
