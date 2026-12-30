// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>IAxesExtensions</c>.</summary>
public sealed class IAxesExtensionsPropertyTests
{
    /// <summary>Checks a new span is taken about the old center of an axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetSpan_KeepsTheCenter()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Whole, Gen.Int[1, 50], Gen.Int[1, 50], static (a, b, c) => new SpanCase(a, b, c)), static input =>
        {
            using var plot = new Plot();
            plot.Axes.SetLimits(input.Center - input.Old, input.Center + input.Old, input.Center - input.Old, input.Center + input.Old);
            var axes = new Axes { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left };
            axes.SetSpanX(input.Span);
            axes.SetSpanY(input.Span * Two);
            var limits = plot.Axes.GetLimits();
            return Math.Abs(limits.HorizontalSpan - input.Span) < Near && Math.Abs(limits.Rect.Center.X - input.Center) < Near
                && Math.Abs(limits.VerticalSpan - (input.Span * Two)) < Near && Math.Abs(limits.Rect.Center.Y - input.Center) < Near;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each point of a path is placed where the axes put it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPixelPaths_PlaceEveryPoint()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Select(Whole, Whole, static (x, y) => new Coordinates(x, y)).Array[0, Six], Gen.Bool, Drawn.Of), static input =>
        {
            using var plot = new Plot();
            plot.Axes.SetLimits(-Reach, Reach, -Reach, Reach);
            _ = plot.GetImage(PictureSide, PictureSide);
            var axes = new Axes { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left, DataRect = plot.LastRender.DataRect };
            var path = new CoordinatePath(input.First, input.Second);
            var pixels = axes.GetPixelPath(path);
            var all = axes.GetPixelPaths([path, path]);
            var right = pixels.Pixels.Count == input.First.Length && pixels.Close == input.Second && all.Length == Two;
            for (var i = 0; right && i < input.First.Length; i++)
            {
                right = pixels.Pixels[i] == axes.GetPixel(input.First[i]) && all[1].Pixels[i] == pixels.Pixels[i];
            }

            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A center and the spans taken about it.</summary>
    /// <param name="Center">The center.</param>
    /// <param name="Old">The half span before.</param>
    /// <param name="Span">The span wanted.</param>
    private readonly record struct SpanCase(int Center, int Old, int Span);
}
