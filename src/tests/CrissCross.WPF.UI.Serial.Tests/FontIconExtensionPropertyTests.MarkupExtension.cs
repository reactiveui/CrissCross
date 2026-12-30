// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Markup;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Markup;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>FontIconExtension</c>.</summary>
public sealed class FontIconExtensionPropertyTests
{
    /// <summary>The largest generated font size.</summary>
    private const int Largest = 80;

    /// <summary>Verifies the font icon extension builds an icon, keeping the default size for zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontIconExtension_ProvidesAnIcon()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 1, 3], Gen.Int[0, Largest], Drawn.Of).Sample(
                static (glyph, size) =>
                {
                    var family = new FontFamily("Arial");
                    var extension = new FontIconExtension(glyph, family) { FontSize = size };
                    var icon = (FontIcon)extension.ProvideValue(null!);
                    var expected = size > 0 ? size : new FontIcon().FontSize;
                    return new FontIconExtension(glyph).Glyph == glyph && icon.Glyph == glyph
                        && Equals(icon.FontFamily, family) && DoubleComparison.AreClose(icon.FontSize, expected);
                },
                iter: 30,
                threads: 1);
            return true;
        }
    }
}
