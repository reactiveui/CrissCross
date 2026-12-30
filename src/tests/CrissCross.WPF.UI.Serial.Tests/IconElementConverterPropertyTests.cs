// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>Properties of <see cref="IconElementConverter"/>.</summary>
public sealed class IconElementConverterPropertyTests
{
    /// <summary>Only the two symbol types convert, each to a symbol icon, and nothing converts back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Converting_TakesOnlySymbols()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Enum<SymbolRegular>(), Gen.Enum<SymbolFilled>(), Gen.Int, Drawn.Of).Sample(
                static (regular, filled, number) =>
                {
                    IconElementConverter converter = new();
                    return converter.CanConvertFrom(null, typeof(SymbolRegular))
                        && converter.CanConvertFrom(null, typeof(SymbolFilled))
                        && !converter.CanConvertFrom(null, typeof(int))
                        && !converter.CanConvertTo(null, typeof(string))
                        && converter.ConvertFrom(null, null, regular) is SymbolIcon { Filled: false } plain
                        && plain.Symbol == regular
                        && converter.ConvertFrom(null, null, filled) is SymbolIcon { Filled: true }
                        && converter.ConvertFrom(null, null, number) is null
                        && ThrowsConvertingBack(converter, number);
                },
                threads: 1,
                iter: 30);
            return true;
        }
    }

    /// <summary>Checks that converting back is refused.</summary>
    /// <param name="converter">The converter.</param>
    /// <param name="value">A value to convert.</param>
    /// <returns>Whether the conversion was refused.</returns>
    private static bool ThrowsConvertingBack(IconElementConverter converter, object value)
    {
        try
        {
            _ = converter.ConvertTo(null, null, value, typeof(string));
            return false;
        }
        catch (NotSupportedException)
        {
            return true;
        }
    }
}
