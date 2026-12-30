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

/// <summary>Checks <c>SymbolIconExtension</c>.</summary>
public sealed class SymbolIconExtensionPropertyTests
{
    /// <summary>The largest generated font size.</summary>
    private const int Largest = 80;

    /// <summary>Verifies the symbol icon extension builds an icon from a symbol or its name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SymbolIconExtension_ProvidesAnIcon()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Enum<SymbolRegular>(), Gen.Bool, Gen.Int[0, Largest], Drawn.Of).Sample(
                static (symbol, filled, size) =>
                {
                    var extension = new SymbolIconExtension(symbol, filled) { FontSize = size };
                    var icon = (SymbolIcon)extension.ProvideValue(null!);
                    var expected = size > 0 ? size : new SymbolIcon().FontSize;
                    return new SymbolIconExtension(symbol).Symbol == symbol
                        && new SymbolIconExtension(symbol.ToString()).Symbol == symbol
                        && icon.Symbol == symbol && icon.Filled == filled
                        && DoubleComparison.AreClose(icon.FontSize, expected);
                },
                iter: 30,
                threads: 1);
            return true;
        }
    }
}
