// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.Gauges.Converters;
#else
using CrissCross.WPF.UI.Controls.Gauges.Converters;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks a number is written with the asked decimal places.</summary>
public sealed class DecimalConverterPropertyTests
{
    /// <summary>Verifies the text has the asked number of decimal places.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Convert_WritesTheAskedDecimalPlaces()
    {
        Gen.Select(Gen.Double[-1e6, 1e6], Gen.Int[0, 10], Drawn.Of).Sample(static (value, places) =>
        {
            var converter = new DecimalConverter();
            var text = (string)converter.Convert([value, places], typeof(string), null!, CultureInfo.InvariantCulture);
            return text == value.ToString($"F{places}", CultureInfo.CurrentCulture)
                && (string)converter.ConvertBack(text, [], null!, CultureInfo.InvariantCulture)[0] == text;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies a count of places outside 0 to 99 writes the nearest count inside it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Convert_LimitsTheDecimalPlaces()
    {
        const int MostPlaces = 99;
        Gen.Select(Gen.Double[-1e6, 1e6], Gen.Int[-1000, 1000], Drawn.Of).Sample(static (value, places) =>
            (string)new DecimalConverter().Convert([value, places], typeof(string), null!, CultureInfo.InvariantCulture)
            == value.ToString($"F{Math.Clamp(places, 0, MostPlaces)}", CultureInfo.CurrentCulture));

        await Task.CompletedTask;
    }

    /// <summary>Verifies too few values give zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Convert_WithOneValue_GivesZero()
    {
        Gen.Double[-1e6, 1e6].Sample(static value => (string)new DecimalConverter().Convert([value], typeof(string), null!, CultureInfo.InvariantCulture) == "0");

        await Task.CompletedTask;
    }
}
