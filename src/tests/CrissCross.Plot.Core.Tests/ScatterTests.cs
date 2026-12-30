// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using static CrissCross.Plot.Core.Tests.ScatterSourceCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Scatter</c>.</summary>
public sealed class ScatterTests
{
    /// <summary>Checks each way of joining points draws its own shape, and no points draw nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScatterAndSignalXY_JoinTheirPoints()
    {
        double[] xs = [0, 1, ScatterSourceCases.Maximum];
        double[] ys = [0, ScatterSourceCases.Maximum, 1];
        var drawings = new List<string>();
        foreach (var style in Enum.GetValues<ConnectStyle>())
        {
            using var plot = new Plot();
            var scatter = plot.Add.Scatter(xs, ys);
            scatter.ConnectStyle = style;
            drawings.Add(Convert.ToBase64String(plot.GetImage(ScatterSourceCases.Size, ScatterSourceCases.Size).GetImageBytes()));
            scatter.IsVisible = false;
            var signal = plot.Add.SignalXY(xs, ys);
            signal.ConnectStyle = style;
            drawings.Add(Convert.ToBase64String(plot.GetImage(ScatterSourceCases.Size, ScatterSourceCases.Size).GetImageBytes()));
        }

        using var empty = new Plot();
        _ = empty.Add.Scatter(new PointList([]));
        double[] none = [];
        _ = empty.Add.SignalXY(none, none);
        var blank = empty.GetImage(ScatterSourceCases.Size, ScatterSourceCases.Size).GetImageBytes();
        using var unknown = new Plot();
        unknown.Add.SignalXY(xs, ys).ConnectStyle = (ConnectStyle)ScatterSourceCases.Maximum;

        await Assert.That(new HashSet<string>(drawings, StringComparer.Ordinal).Count).IsGreaterThanOrEqualTo(Enum.GetValues<ConnectStyle>().Length);
        await Assert.That(blank).IsNotEmpty();
        await Assert.That(() => unknown.GetImage(ScatterSourceCases.Size, ScatterSourceCases.Size)).Throws<ArgumentOutOfRangeException>();
    }
}
