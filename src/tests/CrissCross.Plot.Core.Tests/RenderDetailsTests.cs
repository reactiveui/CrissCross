// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the scale of a drawn axis.</summary>
public sealed class RenderDetailsTests
{
    /// <summary>The length of the data area in pixels.</summary>
    private const float Pixels = 100;

    /// <summary>The value given when there is nothing to measure.</summary>
    private const double Otherwise = -1;

    /// <summary>The end of the range.</summary>
    private const double End = 4;

    /// <summary>The pixels one unit takes.</summary>
    private const double PixelsPerUnit = 25;

    /// <summary>The units one pixel takes.</summary>
    private const double UnitsPerPixel = 0.04;

    /// <summary>Checks drawing an unchanged view keeps the ranges, and a new range or a new axis is noticed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxisLimitsByAxis_IsReadAgainWhenTheViewChanges()
    {
        const int Side = 100;
        using var plot = new Plot();
        plot.Axes.SetLimits(0, End, 0, End);
        plot.RenderInMemory(Side, Side);
        plot.RenderInMemory(Side, Side);
        var before = plot.LastRender;
        plot.RenderInMemory(Side, Side);
        var same = plot.LastRender;
        plot.Axes.SetLimits(0, End + 1, 0, End);
        plot.RenderInMemory(Side, Side);
        var moved = plot.LastRender;
        var added = plot.Axes.AddLeftAxis();
        added.Range = new(0, End);
        plot.RenderInMemory(Side, Side);
        var larger = plot.LastRender;

        await Assert.That(same.AxisLimitsChanged).IsFalse();
        await Assert.That(same.AxisLimitsByAxis).IsSameReferenceAs(before.AxisLimitsByAxis);
        await Assert.That(moved.AxisLimitsChanged).IsTrue();
        await Assert.That(moved.AxisLimitsByAxis[plot.Axes.Bottom]).IsEqualTo(new(0, End + 1));
        await Assert.That(before.AxisLimitsByAxis[plot.Axes.Bottom]).IsEqualTo(new(0, End));
        await Assert.That(larger.AxisLimitsChanged).IsTrue();
        await Assert.That(larger.AxisLimitsByAxis.ContainsKey(added)).IsTrue();
    }

    /// <summary>Checks both scales of a drawn axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Scales_OfADrawnAxis_AreMeasured()
    {
        CoordinateRange range = new(0, End);

        var hasPixels = RenderDetails.TryPixelsPerUnit(range, Pixels, Otherwise, out var pixels);
        var hasUnits = RenderDetails.TryUnitsPerPixel(range, Pixels, Otherwise, out var units);

        await Assert.That(hasPixels && hasUnits).IsTrue();
        await Assert.That(pixels).IsEqualTo(PixelsPerUnit);
        await Assert.That(units).IsEqualTo(UnitsPerPixel);
    }

    /// <summary>Checks an axis that was not drawn gives the other value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Scales_OfAnAxisNotDrawn_GiveTheOtherValue()
    {
        var hasPixels = RenderDetails.TryPixelsPerUnit(null, Pixels, Otherwise, out var pixels);
        var hasUnits = RenderDetails.TryUnitsPerPixel(null, Pixels, Otherwise, out var units);

        await Assert.That(hasPixels || hasUnits).IsFalse();
        await Assert.That(pixels).IsEqualTo(Otherwise);
        await Assert.That(units).IsEqualTo(Otherwise);
    }

    /// <summary>Checks a range without a length has no pixels per unit, but still takes no units per pixel.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Scales_OfAnEmptyRange_OnlyMeasureUnits()
    {
        CoordinateRange range = new(End, End);

        var hasPixels = RenderDetails.TryPixelsPerUnit(range, Pixels, Otherwise, out var pixels);
        var hasUnits = RenderDetails.TryUnitsPerPixel(range, Pixels, Otherwise, out var units);

        await Assert.That(hasPixels).IsFalse();
        await Assert.That(pixels).IsEqualTo(Otherwise);
        await Assert.That(hasUnits).IsTrue();
        await Assert.That(units).IsEqualTo(0D);
    }
}
