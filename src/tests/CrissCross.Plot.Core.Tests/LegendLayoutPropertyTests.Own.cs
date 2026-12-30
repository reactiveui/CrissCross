// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>LegendLayout</c>.</summary>
public sealed partial class LegendLayoutPropertyTests
{
    /// <summary>Checks the empty layout has no items and no area, and a legend with items has both.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NoLegend_PlacesNothing()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, Five], static input =>
        {
            using var plot = new Plot();
            using var paint = Paint.NewDisposablePaint();
            for (var i = 0; i < input; i++)
            {
                var line = plot.Add.Line(0, i, 1, i);
                line.LegendText = "item";
            }

            var none = CrissCross.Plot.LegendLayout.NoLegend;
            var some = plot.Legend.GetLayout(new(PictureSide, PictureSide), paint);
            return none.LegendItems.Length == 0 && none.LabelRects.Length == 0 && none.SymbolRects.Length == 0 && double.IsNaN(none.LegendRect.Left)
                && some.LegendItems.Length == input && some.LegendRect.Width > 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
