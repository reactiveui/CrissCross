// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.LayoutEngines;
using CrissCross.Tests;
using CsCheck;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SubplotCollection</c>.</summary>
public sealed partial class SubplotCollectionPropertyTests
{
    /// <summary>Checks a layout manager and a subplot collection keep what they are told.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LayoutsAndSubplots_KeepTheirSettings()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, CatalogueCases.Most], static size =>
        {
            using var plot = new Plot();
            using var other = new Plot();
            LayoutManager manager = new(plot) { LayoutEngine = new FixedDataArea(new(0, size, size, 0)) };
            manager.Default();
            var ok = manager.LayoutEngine is Automatic;

            SubplotCollection subplots = new();
            var told = 0;
            subplots.PlotAddedAction = plots =>
            {
                SubplotCollection.CopyStyleOntoLastPlot(plots);
                told = plots.Count;
            };
            plot.FigureBackground.Color = Colors.Red;
            subplots.Add(plot);
            subplots.Add(other);
            ok &= told == 1 + 1 && other.FigureBackground.Color.Equals(Colors.Red) && subplots.GetPlots().Length == 1 + 1;
            subplots.Remove(other);
            ok &= subplots.Count == 1 && ReferenceEquals(subplots.GetPlots()[0], plot);

            MultiplotLayoutSnapshot snapshot = new();
            snapshot.Remember(plot, new(0, size, size, 0));
            ok &= snapshot.GetLastRenderRectangle(plot) is { } area && CatalogueCases.Near(area.Right, size);
            snapshot.Forget(plot);
            ok &= snapshot.GetLastRenderRectangle(plot) is null;
            snapshot.Remember(plot, new(0, size, size, 0));
            snapshot.Reset();
            return ok && snapshot.GetPlotAtPixel(new(0, 0)) is null;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
