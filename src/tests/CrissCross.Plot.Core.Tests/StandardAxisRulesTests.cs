// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests the rules shared by the standard axes.</summary>
public sealed class StandardAxisRulesTests
{
    /// <summary>Verifies each tick takes its position and label.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateTicks_PairsPositionsAndLabels()
    {
        var ticks = StandardAxisRules.CreateTicks([1], ["one"]);

        using (Assert.Multiple())
        {
            await Assert.That(ticks[0].Position).IsEqualTo(1);
            await Assert.That(ticks[0].Label).IsEqualTo("one");
            await Assert.That(ticks[0].IsMajor).IsTrue();
        }
    }

    /// <summary>Verifies positions and labels of different lengths are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateTicks_UnequalLengths_Throws() =>
        await Assert.That(static () => StandardAxisRules.CreateTicks([1], [])).Throws<ArgumentException>();

    /// <summary>Verifies a hidden axis takes no room.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Measure_HiddenAxis_IsNothing()
    {
        using var plot = new Plot();
        using var paint = Paint.NewDisposablePaint();
        var across = plot.Axes.AddBottomAxis();
        var up = plot.Axes.AddLeftAxis();
        across.IsVisible = false;
        up.IsVisible = false;

        using (Assert.Multiple())
        {
            await Assert.That(StandardAxisRules.MeasureHorizontal(across, paint)).IsEqualTo(0);
            await Assert.That(StandardAxisRules.MeasureVertical(up, paint)).IsEqualTo(0);
        }
    }

    /// <summary>Verifies an axis without a range takes its size for no data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Measure_NoRange_IsTheSizeWithoutData()
    {
        using var plot = new Plot();
        using var paint = Paint.NewDisposablePaint();
        var across = plot.Axes.AddBottomAxis();
        var up = plot.Axes.AddLeftAxis();

        using (Assert.Multiple())
        {
            await Assert.That(StandardAxisRules.MeasureHorizontal(across, paint)).IsEqualTo(across.SizeWhenNoData);
            await Assert.That(StandardAxisRules.MeasureVertical(up, paint)).IsEqualTo(up.SizeWhenNoData);
        }
    }
}
