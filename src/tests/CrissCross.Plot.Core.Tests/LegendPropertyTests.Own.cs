// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Legend</c>.</summary>
public sealed partial class LegendPropertyTests
{
    /// <summary>Checks the legend asks its layout where the items go: a narrower one stacks them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Layout_PlacesTheItems()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[Two, Five], static input =>
        {
            using var plot = new Plot();
            for (var i = 0; i < input; i++)
            {
                var line = plot.Add.Line(0, i, 1, i);
                line.LegendText = "item";
            }

            _ = plot.ShowLegend();
            var wrapped = OwnCases.Bytes(plot);
            var layout = new CountingLayout();
            plot.Legend.Layout = layout;
            var again = OwnCases.Bytes(plot);
            return ReferenceEquals(plot.Legend.Layout, layout) && layout.Items == input && wrapped.AsSpan().SequenceEqual(again);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A layout a user might add, which counts the items and places them as the default does.</summary>
    private sealed class CountingLayout : ILegendLayout
    {
        /// <summary>Gets the number of items last laid out.</summary>
        public int Items { get; private set; }

        /// <inheritdoc/>
        public LegendLayout GetLayout(Legend legend, LegendItem[] items, PixelSize maxSize, Paint paint)
        {
            Items = items.Length;
            return new CrissCross.Plot.LegendLayouts.Wrapping().GetLayout(legend, items, maxSize, paint);
        }
    }
}
