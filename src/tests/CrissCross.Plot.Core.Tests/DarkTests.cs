// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.NamedColors;
using CrissCross.Plot.PlotStyles;
using CrissCross.Plot.Plottables;
using CrissCross.Plot.Reporting;
using CrissCross.Plot.Statistics;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Dark</c>.</summary>
public sealed class DarkTests
{
    /// <summary>Checks each built in style colors the whole plot.</summary>
    /// <param name="isDark">Whether to use the dark style.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task Styles_ColorThePlot(bool isDark)
    {
        using var plot = new Plot();
        IPlotStyle style = isDark ? new Dark() : new Light();

        plot.SetStyle(style);
        var applied = plot.GetStyle();

        await Assert.That(applied.FigureBackgroundColor).IsEqualTo(style.FigureBackgroundColor);
        await Assert.That(applied.DataBackgroundColor).IsEqualTo(style.DataBackgroundColor);
        await Assert.That(applied.AxisColor).IsEqualTo(style.AxisColor);
        await Assert.That(applied.LegendBackgroundColor).IsEqualTo(style.LegendBackgroundColor);
        await Assert.That(applied.LegendFontColor).IsEqualTo(style.LegendFontColor);
        await Assert.That(applied.LegendOutlineColor).IsEqualTo(style.LegendOutlineColor);
        await Assert.That(applied.GridMajorLineColor).IsEqualTo(style.GridMajorLineColor);
    }

    /// <summary>Checks the remaining short forms of plottables and helpers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Others_ShortFormsFillInTheRest()
    {
        using var plot = new Plot();
        PlotCollection collection = new();
        collection.Add(plot, "a");
        var logger = plot.Add.DataLogger();
        logger.Add(1, SharedShortFormCases.Value);
        logger.ViewJump();
        logger.ViewSlide();
        var streamer = plot.Add.DataStreamer(SharedShortFormCases.Count);
        streamer.Add(SharedShortFormCases.Value);
        streamer.ViewWipeRight();
        streamer.Clear();
        _ = plot.GetImage(SharedShortFormCases.Size, SharedShortFormCases.Size);
        Colormaps.Viridis map = new();

        await Assert.That(logger.GetNearest(new(1, SharedShortFormCases.Value), plot.RenderManager.LastRender.DataRect).IsReal).IsTrue();
        await Assert.That(streamer.Data.CountTotal).IsEqualTo(0);
        await Assert.That(map.GetColor(1, SharedShortFormCases.Count, 0)).IsEqualTo(map.GetColor(1, SharedShortFormCases.Count, 0, 1));
        await Assert.That(map.GetImageHorizontal(SharedShortFormCases.Count).Height).IsEqualTo(SharedShortFormCases.Count);
        await Assert.That(new NamedColorTableAttribute().Source).IsNull();
        await Assert.That(new NamedColorTableAttribute(typeof(Colors)).Source).IsEqualTo(typeof(Colors));
        await Assert.That(new Dark().WhereDifferentFrom(new Dark())).IsNotNull();
        await Assert.That(new Light().WhereDifferentFrom(new Dark())).IsNotNull();
        await Assert.That(((double[])[.. KernelDensity.Estimate(SharedShortFormCases.SampleValues, [1])]).Length).IsEqualTo(SharedShortFormCases.SampleValues.Length);
    }
}
