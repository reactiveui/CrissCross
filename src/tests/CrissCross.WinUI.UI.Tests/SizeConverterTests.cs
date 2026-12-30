// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Windows.Foundation;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;
using GaugeConverters = CrissCross.Reactive.WinUI.UI.Controls.Gauges.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;
using GaugeConverters = CrissCross.WinUI.UI.Controls.Gauges.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>SizeConverter</c> of the gauge.</summary>
public sealed class SizeConverterTests
{
    /// <summary>The gauge converter reads the side of the size that it is asked for.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GaugeConverters_SizeAndPlaceTheParts()
    {
        const double side = 4D;
        var size = new GaugeConverters.SizeConverter();
        var bounds = new Size(side, side + side);
        var seen = ($"{size.Convert(bounds, typeof(double), "Height", string.Empty)} {size.Convert(bounds, typeof(double), "Width", string.Empty)} "
                + $"{size.Convert(bounds, typeof(double), null!, string.Empty)}");

        await Assert.That(seen).IsEqualTo("8 4 0");
    }

    /// <summary>The way back passes the value on unchanged.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ConvertBack_OfGaugeAndCaseConverters_KeepsTheValue()
    {
        var seen = (new GaugeConverters.SizeConverter().ConvertBack("Sample", typeof(object), null!, string.Empty) is "Sample");

        await Assert.That(seen).IsTrue();
    }
}
