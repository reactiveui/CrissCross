// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>DataLoggerSource</c>.</summary>
public sealed partial class DataLoggerSourcePropertyTests
{
    /// <summary>Checks the pixels to draw include each point's place, across and then up, or up and then across when rotated.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPixelsToDrawHorizontallyAndVertically_PassThroughEveryPoint()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, Ten].Array[Two, Six], static input =>
        {
            using var plot = new Plot();
            var points = new List<Coordinates>();
            for (var i = 0; i < input.Length; i++)
            {
                points.Add(new(i + 1, input[i]));
            }

            plot.Axes.SetLimits(0, Ten + 1, 0, Ten + 1);
            _ = OwnCases.Bytes(plot);
            var source = new DataLoggerSource(points);
            using var surface = SKSurface.Create(new SKImageInfo(PictureSide, PictureSide));
            using RenderPack pack = new(plot, new(0, PictureSide, PictureSide, 0), surface.Canvas);
            pack.CalculateLayout();
            var axes = new Axes { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left, DataRect = pack.DataRect };
            var across = source.GetPixelsToDrawHorizontally(pack, axes, ConnectStyle.Straight);
            var up = source.GetPixelsToDrawVertically(pack, axes, ConnectStyle.Straight);
            var right = true;
            foreach (var point in points)
            {
                var flat = axes.GetPixel(point);
                var turned = axes.GetPixel(new(point.Y, point.X));
                right &= OwnCases.Contains(across, flat) && OwnCases.Contains(up, turned);
            }

            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
