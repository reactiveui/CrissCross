// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>Public member properties of <c>SymbolIconSource</c>.</summary>
public sealed partial class SymbolIconSourcePropertyTests
{
    /// <summary>The created icon takes the symbol and foreground of its source.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateIconElement_CarriesTheForeground()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Enum<SymbolRegular>(), PickerContract.Colours, Drawn.Of).Sample(
                static (symbol, colour) =>
                {
                    SolidColorBrush brush = new(colour);
                    SymbolIconSource source = new() { Symbol = symbol };
                    source.SetValue(SymbolIconSource.ForegroundProperty, brush);
                    return source.CreateIconElement() is SymbolIcon icon
                        && icon.Symbol == symbol
                        && ReferenceEquals(icon.Foreground, brush);
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }
}
