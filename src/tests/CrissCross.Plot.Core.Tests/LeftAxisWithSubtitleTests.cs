// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels.Experimental;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>LeftAxisWithSubtitle</c>.</summary>
public sealed class LeftAxisWithSubtitleTests
{
    /// <summary>Checks an axis with a subtitle takes more room for it, and draws it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SubtitleAxis_MakesRoomAndDraws()
    {
        using var plot = new Plot();
        _ = plot.Add.Line(0, 0, 1, 1);
        var axis = new LeftAxisWithSubtitle { LabelText = "Title" };
        plot.Axes.Remove(plot.Axes.Left);
        plot.Axes.AddLeftAxis(axis);
        using var paint = Paint.NewDisposablePaint();
        var empty = axis.Measure(paint);
        var without = plot.GetImage(AxisAndPanelCases.Width, AxisAndPanelCases.Height).GetImageBytes();
        var narrow = axis.Measure(paint);

        axis.SubLabelText = "Subtitle";
        var with = plot.GetImage(AxisAndPanelCases.Width, AxisAndPanelCases.Height).GetImageBytes();
        var wide = axis.Measure(paint);
        axis.IsVisible = false;
        var hidden = axis.Measure(paint);
        _ = plot.GetImage(AxisAndPanelCases.Width, AxisAndPanelCases.Height);

        await Assert.That(axis.SubLabelText).IsEqualTo("Subtitle");
        await Assert.That(empty).IsGreaterThanOrEqualTo(0);
        await Assert.That(wide).IsGreaterThanOrEqualTo(narrow);
        await Assert.That(with.AsSpan().SequenceEqual(without)).IsFalse();
        await Assert.That(hidden).IsEqualTo(0);
    }
}
