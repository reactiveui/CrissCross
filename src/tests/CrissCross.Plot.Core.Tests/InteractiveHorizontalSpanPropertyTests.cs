// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables.Interactive;
using CrissCross.Tests;
using static CrissCross.Plot.Core.Tests.PlottableMemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>InteractiveHorizontalSpan</c>.</summary>
public sealed partial class InteractiveHorizontalSpanPropertyTests
{
    /// <summary>Checks the interactive items are drawn with the styles they hand out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InteractiveItems_UseTheirStyles()
    {
        var checks = PropertyCheck.Holds(Number, static width =>
        {
            using var plot = new Plot();
            LineStyle[] lines =
            [
                new InteractiveHorizontalSpan().LineStyle, new InteractiveRectangle().LineStyle, new InteractiveVerticalSpan().LineStyle,
                new InteractiveHorizontalLine().LineStyle, new InteractiveHorizontalLineSegment().LineStyle, new InteractiveVerticalLineSegment().LineStyle,
            ];
            FillStyle[] fills = [new InteractiveHorizontalSpan().FillStyle, new InteractiveRectangle().FillStyle, new InteractiveVerticalSpan().FillStyle];
            var marker = plot.Add.InteractiveMarker(new(width, width));
            marker.MarkerStyle.Size = width;
            foreach (var line in lines)
            {
                line.Width = width;
            }

            foreach (var fill in fills)
            {
                fill.Color = Colors.Red;
            }

            return PlottableMemberCases.Near(marker.MarkerStyle.Size, width) && Array.TrueForAll(lines, line => PlottableMemberCases.Near(line.Width, width))
                && Array.TrueForAll(fills, static fill => fill.Color == Colors.Red);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
