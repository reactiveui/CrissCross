// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>TextLineMetrics</c>.</summary>
public sealed class TextLineMetricsPropertyTests
{
    /// <summary>Checks a measured line keeps the height and metrics a font of any size reports.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LineHeightAndMetrics_AreThoseOfTheFont()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, 60], static input =>
        {
            using var font = new SKFont { Size = input };
            var spacing = font.GetFontMetrics(out var metrics);
            var item = new TextLineMetrics(spacing, metrics);
            return Exactly.Same(item.LineHeight, spacing) && item.Metrics.Ascent.CompareTo(metrics.Ascent) == 0 && item == new TextLineMetrics(spacing, metrics)
                && item != item with { LineHeight = spacing + 1 };
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
