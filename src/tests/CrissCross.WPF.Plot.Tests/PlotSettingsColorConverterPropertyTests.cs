// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows;
using System.Windows.Data;
using CsCheck;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules of the color picker converter over generated input.</summary>
public sealed class PlotSettingsColorConverterPropertyTests
{
    /// <summary>Checks a color survives the trip to the picker and back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColorConverter_RoundTrips()
    {
        PlotSettingsColorConverter converter = new();
        ChartGen.HexColor.Sample(color =>
        {
            var picked = converter.Convert(color, typeof(object), string.Empty, CultureInfo.InvariantCulture);
            return (string)converter.ConvertBack(picked, typeof(string), string.Empty, CultureInfo.InvariantCulture) == color;
        });

        await Assert.That(converter.Convert(" ", typeof(object), string.Empty, CultureInfo.InvariantCulture)).IsEqualTo(System.Windows.Media.Colors.Gray);
        await Assert.That(converter.Convert(1, typeof(object), string.Empty, CultureInfo.InvariantCulture)).IsEqualTo(DependencyProperty.UnsetValue);
        await Assert.That(converter.ConvertBack(1, typeof(string), string.Empty, CultureInfo.InvariantCulture)).IsEqualTo(Binding.DoNothing);
    }
}
