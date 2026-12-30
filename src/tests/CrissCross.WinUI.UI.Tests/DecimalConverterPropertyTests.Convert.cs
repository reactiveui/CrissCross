// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Gauges.Converters;
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls.Gauges.Converters;
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what <c>DecimalConverter</c> does.</summary>
public sealed partial class DecimalConverterPropertyTests
{
    /// <summary>The widest number that is tried.</summary>
    private const int Largest = 100_000;

    /// <summary>The most decimals that are asked for.</summary>
    private const int Decimals = 6;

    /// <summary>A number is formatted with the asked number of decimals, and anything else reads zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Decimal_FormatsWithTheAskedDecimals() =>
        await Assert.That(await UiProperty.Sample(
            static () => new DecimalConverter(),
            Gen.Select(Gen.Int[-Largest, Largest], Gen.Int[0, Decimals], Gen.Bool, Drawn.Of),
            static (converter, input) =>
            {
                var (value, decimals, asText) = input;
                object parameter = asText ? decimals.ToString(CultureInfo.InvariantCulture) : decimals;
                var expected = ((double)value).ToString($"F{decimals.ToString(CultureInfo.InvariantCulture)}", CultureInfo.CurrentCulture);
                return Equals(converter.Convert((double)value, typeof(string), parameter, string.Empty), expected)
                    && Equals(converter.Convert(value, typeof(string), parameter, string.Empty), "0");
            })).IsTrue();
}
