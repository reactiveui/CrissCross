// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using SkiaSharp;
using static CrissCross.Plot.Core.Tests.TextAndPaintCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Paint</c>.</summary>
public sealed class PaintTests
{
    /// <summary>Checks a paint reports the alignment it was given, and refuses what it does not know.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Paint_AlignmentAndFilters()
    {
        using var paint = Paint.NewDisposablePaint();

        foreach (var alignment in Enum.GetValues<HorizontalAlignment>())
        {
            paint.TextAlign = alignment;
            await Assert.That(paint.TextAlign).IsEqualTo(alignment);
        }

        paint.SetResizeFilter(ResizeFilter.NearestNeighbor);
        await Assert.That(paint.SKSamplingOptions.Filter).IsEqualTo(SKFilterMode.Nearest);
        paint.SetResizeFilter(ResizeFilter.Bilinear);
        await Assert.That(paint.SKSamplingOptions.Filter).IsEqualTo(SKFilterMode.Linear);
        paint.SetResizeFilter(ResizeFilter.Bicubic);
        await Assert.That(paint.SKSamplingOptions.UseCubic).IsTrue();
        await Assert.That(() => paint.SetResizeFilter((ResizeFilter)MaximumSize)).Throws<ArgumentOutOfRangeException>();

        paint.SKTextAlign = (SKTextAlign)MaximumSize;
        await Assert.That(() => paint.TextAlign).Throws<NotSupportedException>();
    }
}
