// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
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

/// <summary>Checks <c>NumericPushButtonExtensions</c>.</summary>
public sealed class NumericPushButtonExtensionsPropertyTests
{
    /// <summary>The largest value and the most places generated.</summary>
    private const int Range = 100;

    /// <summary>The parts a generated number is divided by, to give it decimal places.</summary>
    private const double Parts = 10;

    /// <summary>The most places a value is rounded to.</summary>
    private const int MostPlaces = 15;

    /// <summary>Verifies the content is the rounded value and the units, on one line or two.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task UpdateSpinButtonContent_ShowsTheValueAndUnits()
    {
        Gen.Select(Gen.Int[-Range, Range], Gen.Int[-MostPlaces, Range], Gen.String.AlphaNumeric, Gen.Bool, Drawn.Of).Sample(
            static (tenths, places, units, newLine) =>
            {
                using var button = new NumericPushButton { Minimum = -Range, Maximum = Range, DecimalPlaces = places, Units = units, UnitsOnNewLine = newLine };
                button.Value = tenths / Parts;
                var updated = button.UpdateSpinButtonContent();
                var rounded = Math.Round(button.Value, Math.Clamp(places, 0, MostPlaces));
                var expected = string.Create(CultureInfo.CurrentCulture, $"{rounded}{(newLine ? "\r\n" : " ")}{units}");
                return ReferenceEquals(updated, button) && Equals(button.Content, expected);
            },
            iter: 25,
            threads: 1);
        await Assert.That(((NumericPushButton?)null).UpdateSpinButtonContent() is null).IsTrue();
    }
}
