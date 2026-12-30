// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>LegendItem</c>.</summary>
public sealed class LegendItemTests
{
    /// <summary>Checks a decorator passes everything to the item it wraps.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Decorator_PassesToItsItem()
    {
        using var plot = new Plot();
        var signal = plot.Add.Signal(SharedShortFormCases.SampleValues);
        DraggablePlottableDecorator decorator = new(signal);
        plot.PlottableList.Add(decorator);
        Axes axes = new() { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left };
        decorator.Axes = axes;
        decorator.IsVisible = false;
        var hidden = signal.IsVisible;
        decorator.IsVisible = true;
        _ = plot.GetImage(SharedShortFormCases.Size, SharedShortFormCases.Size);

        await Assert.That(hidden).IsFalse();
        await Assert.That(decorator.IsVisible).IsTrue();
        await Assert.That(signal.Axes).IsSameReferenceAs(axes);
        await Assert.That(decorator.Axes).IsSameReferenceAs(axes);
        await Assert.That(decorator.GetAxisLimits()).IsEqualTo(signal.GetAxisLimits());
        await Assert.That(((LegendItem[])[.. decorator.LegendItems]).Length).IsEqualTo(((LegendItem[])[.. signal.LegendItems]).Length);
        await Assert.That(decorator.IsHit(signal.Axes.GetPixel(new(0, 1)), SharedShortFormCases.Pixels)).IsTrue();
    }
}
