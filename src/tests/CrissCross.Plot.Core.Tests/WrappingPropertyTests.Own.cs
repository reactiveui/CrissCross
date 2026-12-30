// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Wrapping</c>.</summary>
public sealed class WrappingPropertyTests
{
    /// <summary>Checks every label is placed inside the legend, and no two on top of each other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetLayout_KeepsItemsWithinTheSize()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, Ten], Gen.Int[Reach / Two, PictureSide], static (count, width) => new LegendCase(count, width)), static input =>
        {
            using var plot = new Plot();
            using var paint = Paint.NewDisposablePaint();
            var items = new LegendItem[input.Count];
            for (var i = 0; i < items.Length; i++)
            {
                items[i] = new() { LabelText = "item" };
            }

            var layout = new CrissCross.Plot.LegendLayouts.Wrapping().GetLayout(plot.Legend, items, new(input.Width, PictureSide * Ten), paint);
            var right = layout.LabelRects.Length == items.Length && layout.LegendRect.Width <= input.Width;
            for (var i = 1; right && i < layout.LabelRects.Length; i++)
            {
                var before = layout.LabelRects[i - 1];
                var after = layout.LabelRects[i];
                right = after.Left >= before.Right || after.Top >= before.Bottom;
            }

            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A number of items and the width they have.</summary>
    /// <param name="Count">The number.</param>
    /// <param name="Width">The width.</param>
    private readonly record struct LegendCase(int Count, int Width);
}
