// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CsCheck;
using Microsoft.Maui.Controls;
using SkiaSharp;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="PlotControl"/>.</summary>
public sealed partial class MauiPlotPropertyTests
{
    /// <summary>Checks gesture positions become plot pixels.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GesturePositions_BecomePixels()
    {
        var value = Gen.Int[0, PlotGenerators.Size];

        Gen.Select(value, value, Drawn.Of).Sample(static (x, y) =>
        {
            var pan = new PanUpdatedEventArgs(GestureStatus.Running, 0, x, y).ToPixel();
            var point = new Point(x, y).ToPixel();
            var scaled = new Point(x, y).ToPixelScaled(1, 1);
            var skia = new SKPoint(x, y).ToPixel();
            return PlotGenerators.IsNear(pan.X, x) && PlotGenerators.IsNear(point.Y, y) && scaled.Equals(point) && skia.Equals(point);
        });

        await Assert.That(value).IsNotNull();
    }
}
