// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.OverlayCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>TINPlot</c>.</summary>
public sealed partial class TINPlotPropertyTests
{
    /// <summary>Checks a network spans its points, follows new points, and draws every one of its parts in its own style.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Network_SpansItsPointsAndDrawsItsParts()
    {
        var points = Gen.Select(Gen.Int[0, OverlayCases.Largest], Gen.Int[0, OverlayCases.Largest], Drawn.Of).Array[0, OverlayCases.MaximumPoints];
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(points, Gen.Int[0, 1 + 1 + 1 + 1], Drawn.Of), static input =>
        {
            var (extra, part) = input;
            List<Coordinates3d> all = [new(0, 0, 0), new(OverlayCases.Largest, 0, 1), new(0, OverlayCases.Largest, 1 + 1), new(OverlayCases.Largest, OverlayCases.Largest, 0)];
            foreach (var (x, y) in extra)
            {
                all.Add(new(x, y, (x + y) / (double)OverlayCases.Largest));
            }

            using var plot = new Plot();
            var network = new TINPlot(all) { LegendText = "net", ContourLineInterval = 1 / (double)(1 + 1) };
            _ = plot.Add.Plottable(network);
            var drawn = plot.GetImage(OverlayCases.Size, OverlayCases.Size).GetImageBytes();
            var limits = network.GetAxisLimits();
            LegendItem[] listed = [.. network.LegendItems];
            var spans = OverlayCases.Matches(limits.Left, limits.Right, 0, OverlayCases.Largest) && OverlayCases.Matches(limits.Bottom, limits.Top, 0, OverlayCases.Largest);

            Restyle(network, part);
            var restyled = !plot.GetImage(OverlayCases.Size, OverlayCases.Size).GetImageBytes().AsSpan().SequenceEqual(drawn);
            network.Update([new(0, 0, 0), new(1, 0, 0), new(0, 1, 0)]);
            return spans && restyled && listed.Length == 1 && listed[0].LabelText == "net" && network.GetAxisLimits().Right < OverlayCases.Largest;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
