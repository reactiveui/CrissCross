// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;
using GaugeConverters = CrissCross.Reactive.WinUI.UI.Controls.Gauges.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;
using GaugeConverters = CrissCross.WinUI.UI.Controls.Gauges.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>PointerCenterConverter</c>.</summary>
public sealed class PointerCenterConverterTests
{
    /// <summary>The gauge converter places the pointer by half its size.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GaugeConverters_SizeAndPlaceTheParts()
    {
        const double side = 4D;
        var pointer = (Microsoft.UI.Xaml.Media.TransformGroup)new GaugeConverters.PointerCenterConverter().Convert(side, typeof(object), null!, string.Empty);
        var seen = ((Microsoft.UI.Xaml.Media.TranslateTransform)pointer.Children[1]).X;

        const double halfTheSide = 2D;
        await Assert.That(seen).IsEqualTo(halfTheSide);
    }

    /// <summary>The way back passes the value on unchanged.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ConvertBack_OfGaugeAndCaseConverters_KeepsTheValue()
    {
        var seen = (new GaugeConverters.PointerCenterConverter().ConvertBack("Sample", typeof(object), null!, string.Empty) is "Sample");

        await Assert.That(seen).IsTrue();
    }
}
