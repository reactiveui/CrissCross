// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>DraggablePlottableDecorator</c>.</summary>
public sealed partial class DraggablePlottableDecoratorPropertyTests
{
    /// <summary>Checks the decorator draws and lists its source, is hit where the source was drawn, and not once disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SourceLegendItemsIsHitRenderAndDispose_StandForTheSource()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[-Five, Five], static input =>
        {
            using var plot = new Plot();
            var source = plot.Add.Marker(input, input, MarkerShape.FilledSquare, Ten, Colors.Black);
            source.LegendText = "m";
            _ = plot.PlottableList.Remove(source);
            var decorator = new DraggablePlottableDecorator(source);
            _ = plot.Add.Plottable(decorator);
            plot.Axes.SetLimits(-Ten, Ten, -Ten, Ten);
            _ = plot.GetImage(PictureSide, PictureSide);
            var pixel = plot.GetPixel(new(input, input));
            var items = new List<LegendItem>(decorator.LegendItems);
            var right = ReferenceEquals(decorator.Source, source) && items.Count == 1 && items[0].LabelText == "m" && decorator.IsHit(pixel, Two);
            decorator.Dispose();
            return right && !decorator.IsHit(pixel, Two);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
