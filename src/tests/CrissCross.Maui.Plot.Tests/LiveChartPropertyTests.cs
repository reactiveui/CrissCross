// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot;
using CsCheck;
using Microsoft.Maui.Controls;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif
using SkiaSharp;
using SkiaSharp.Views.Maui;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="LiveChart"/>.</summary>
public sealed partial class LiveChartPropertyTests
{
    /// <summary>Checks a typed count is kept between one and the largest count the editor allows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToCount_LimitsTypedCounts()
    {
        var typed = Gen.OneOf(PlotGenerators.Value, Gen.OneOf(double.MinValue, double.MaxValue, long.MaxValue));

        Gen.Select(typed, Gen.Int, Drawn.Of).Sample(static (value, maximum) =>
            LiveChart.ToCount(value, maximum) == (int)Math.Min(Math.Max(value, 1), Math.Max(1, maximum)));

        await Assert.That(LiveChart.ToCount(double.MaxValue, LiveChart.DefaultMaximumTypedCount)).IsEqualTo(LiveChart.DefaultMaximumTypedCount);
    }

    /// <summary>Checks the records keep their data and compare by it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DataRecords_CompareByTheirData()
    {
        var records = Gen.Enum<UserPlotType>();

        records.Sample(static type =>
        {
            var data = Data(type);
            return data.Equals(data) && !string.IsNullOrEmpty(data.ToString());
        });

        await Assert.That(records).IsNotNull();
    }

    /// <summary>Checks a position in the view is scaled to the canvas, and left alone before the view is measured.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToCanvasPixel_ScalesMeasuredSides()
    {
        var side = Gen.Int[-1, PlotGenerators.Size];

        Gen.Select(side, side, side, side, side, side, Drawn.Of).Sample(static (x, y, width, height, canvasWidth, canvasHeight) =>
        {
            var pixel = LiveChart.ToCanvasPixel(new(x, y), width, height, new(canvasWidth, canvasHeight));
            var scaleX = width > 0 && canvasWidth > 0 ? (double)canvasWidth / width : 1;
            var scaleY = height > 0 && canvasHeight > 0 ? (double)canvasHeight / height : 1;
            return PlotGenerators.IsNear(pixel.X, (float)(x * scaleX)) && PlotGenerators.IsNear(pixel.Y, (float)(y * scaleY));
        });

        await Assert.That(side).IsNotNull();
    }
}
