// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>ColorBar</c>.</summary>
public sealed class ColorBarTests
{
    /// <summary>Checks a color bar shows the colors of its source beside the data area.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColorBar_ShowsItsColorsBesideTheData()
    {
        using var plot = Picture.Blank();
        double[][] rows = [[0, 1], [1, 0]];
        var map = plot.Add.Heatmap(new RectangularGrid<double>(rows));
        map.Colormap = new Colormaps.Viridis();
        map.Position = new(-1, 1, -1, 1);
        var scale = map.Colormap.GetColor(0);
        var without = Picture.Of(plot).Outside(scale);
        _ = plot.Add.ColorBar(map);
        var with = Picture.Of(plot);
        await Assert.That(without).IsEqualTo(0);
        await Assert.That(with.Find(scale).Third).IsGreaterThan(Picture.Margin + Picture.Data);
    }
}
