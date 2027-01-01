// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Plot.Plottables;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>SignalXY</c>.</summary>
public sealed class SignalXYTests
{
    /// <summary>Checks a source with its own search is asked for the nearest point.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SignalXY_AsksASourceThatSearches()
    {
        var signal = new SignalXY(new SignalXYSourceStandIn());

        await Assert.That(signal.GetNearest(default, default).Index).IsEqualTo(nameof(IGetNearest.GetNearest).Length);
        await Assert.That(signal.GetNearestX(default, default).Index).IsEqualTo(nameof(IGetNearest.GetNearestX).Length);
    }

    /// <summary>Checks the pixels of a source of the caller are drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_DrawsThePixelsOfACustomSource()
    {
        var empty = DrawSource(new());
        var line = DrawSource(new() { Pixels = [new(0, 0), new(SharedShortFormCases.Size, SharedShortFormCases.Size)] });

        await Assert.That(line.AsSpan().SequenceEqual(empty)).IsFalse();
    }

    /// <summary>Checks signals with their own positions give the pixels of each column, across and up.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SignalXY_GivesPixelsBothWays()
    {
        using var plot = new Plot();
        double[] xs = [0, 1, 2, SharedShortFormCases.Value];
        var item = plot.Add.SignalXY(xs, SharedShortFormCases.SampleValues);
        _ = plot.GetImage(SharedShortFormCases.Size, SharedShortFormCases.Size);
        using SKBitmap bitmap = new(SharedShortFormCases.Size, SharedShortFormCases.Size);
        using SKCanvas canvas = new(bitmap);
        using RenderPack pack = new(plot, new(0, SharedShortFormCases.Size, SharedShortFormCases.Size, 0), canvas);
        pack.CalculateLayout();
        SignalXYSourceGenericArray<double, double> fromArray = new(xs, SharedShortFormCases.SampleValues);
        SignalXYSourceGenericList<double, double> fromList = new([.. xs], [.. SharedShortFormCases.SampleValues]);
        IndexRange all = new(0, xs.Length - 1);

        await Assert.That(fromArray.GetPixelsToDrawHorizontally(pack, item.Axes, ConnectStyle.Straight).Length).IsGreaterThan(0);
        await Assert.That(fromArray.GetPixelsToDrawVertically(pack, item.Axes, ConnectStyle.Straight).Length).IsGreaterThan(0);
        await Assert.That(fromArray.GetColumnPixelsX(1, all, pack, item.Axes)).IsNotNull();
        await Assert.That(fromArray.GetColumnPixelsY(1, all, pack, item.Axes)).IsNotNull();
        await Assert.That(fromList.GetPixelsToDrawHorizontally(pack, item.Axes, ConnectStyle.Straight).Length).IsGreaterThan(0);
        await Assert.That(fromList.GetPixelsToDrawVertically(pack, item.Axes, ConnectStyle.Straight).Length).IsGreaterThan(0);
        await Assert.That(fromList.GetColumnPixelsX(1, all, pack, item.Axes)).IsNotNull();
        await Assert.That(fromList.GetColumnPixelsY(1, all, pack, item.Axes)).IsNotNull();
    }

    /// <summary>Draws a plot of one source on fixed axes.</summary>
    /// <param name="source">The source.</param>
    /// <returns>The bytes of the picture.</returns>
    private static byte[] DrawSource(SignalXYSourceStandIn source)
    {
        using var plot = new Plot();
        _ = plot.Add.Plottable(new SignalXY(source));
        plot.Axes.SetLimits(0, 1, 0, 1);
        return plot.GetImage(SharedShortFormCases.Size, SharedShortFormCases.Size).GetImageBytes();
    }
}
