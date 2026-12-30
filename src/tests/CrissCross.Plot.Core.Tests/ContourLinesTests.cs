// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using static CrissCross.Plot.Core.Tests.DrawingOptionCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>ContourLines</c>.</summary>
public sealed class ContourLinesTests
{
    /// <summary>Checks contour lines take chosen levels and colors, and need points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContourLines_UseTheirLevels()
    {
        using var plot = new Plot();
        Coordinates3d[] points = [new(0, 0, 0), new(1, 0, 1), new(0, 1, DrawingOptionCases.Maximum), new(1, 1, 1)];
        var contour = plot.Add.ContourLines(points);
        var automatic = contour.ContourLineLevels;
        contour.SetContourLineLevels(DrawingOptionCases.Levels);
        contour.Update(points);
        var plain = plot.GetImage(PlotSize, PlotSize).GetImageBytes();
        contour.Colormap = new Colormaps.Turbo();
        var colored = plot.GetImage(PlotSize, PlotSize).GetImageBytes();
        contour.IsVisible = false;
        _ = plot.GetImage(PlotSize, PlotSize);

        await Assert.That(automatic).IsNull();
        await Assert.That(contour.ContourLineLevels).IsEquivalentTo(DrawingOptionCases.Levels);
        await Assert.That(plain.AsSpan().SequenceEqual(colored)).IsFalse();
        await Assert.That(() => contour.Update([])).Throws<InvalidOperationException>();

        contour.SetContourLineLevels(null);
        await Assert.That(contour.ContourLineLevels).IsNull();
    }
}
