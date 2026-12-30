// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>DataSourceUtilities</c>.</summary>
public sealed class DataSourceUtilitiesTests
{
    /// <summary>Checks data utilities fill in the offsets, scales and axes left out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DataSources_ShortFormsFillInScalesAndAxes()
    {
        using var plot = new Plot();
        _ = plot.Add.Signal(SharedShortFormCases.SampleValues);
        _ = plot.GetImage(SharedShortFormCases.Size, SharedShortFormCases.Size);
        var render = plot.RenderManager.LastRender;
        Coordinates at = new(1, SharedShortFormCases.Value);
        var x = plot.Axes.Bottom;
        var unscaled = DataSourceUtilities.UnScaleCoordinate(at, render, new(1, 0, 1, 0), null, null);

        await Assert.That(DataSourceUtilities.UnScaleCoordinate(at, render, 1)).IsEqualTo(unscaled);
        await Assert.That(DataSourceUtilities.UnScaleCoordinate(at, render, SharedShortFormCases.Value)).IsEqualTo(DataSourceUtilities.UnScaleCoordinate(
            at,
            render,
            new(SharedShortFormCases.Value, 0, 1, 0),
            null,
            null));
        await Assert.That(DataSourceUtilities.UnScaleCoordinate(at, render, SharedShortFormCases.Value, 1)).IsEqualTo(DataSourceUtilities.UnScaleCoordinate(
            at,
            render,
            new(SharedShortFormCases.Value, 1, 1, 0),
            null,
            null));
        await Assert.That(DataSourceUtilities.UnScaleCoordinate(at, render, 1, 1, SharedShortFormCases.Value)).IsEqualTo(DataSourceUtilities.UnScaleCoordinate(
            at,
            render,
            new(
            1,
            1,
            SharedShortFormCases.Value,
            0),
            null,
            null));
        await Assert.That(DataSourceUtilities.UnScaleCoordinate(at, render, 1, 1, 1, SharedShortFormCases.Value)).IsEqualTo(DataSourceUtilities.UnScaleCoordinate(
            at,
            render,
            new(
            1,
            1,
            1,
            SharedShortFormCases.Value),
            null,
            null));
        await Assert.That(DataSourceUtilities.UnScaleCoordinate(at, render, 1, 1, 1, SharedShortFormCases.Value, x)).IsEqualTo(DataSourceUtilities.UnScaleCoordinate(
            at,
            render,
            new(
            1,
            1,
            1,
            SharedShortFormCases.Value),
            x,
            null));
    }

    /// <summary>Checks the nearest point searches fill in the axis left out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetNearest_ShortFormsFillInAxes()
    {
        using var plot = new Plot();
        var signal = plot.Add.Signal(SharedShortFormCases.SampleValues);
        _ = plot.GetImage(SharedShortFormCases.Size, SharedShortFormCases.Size);
        var render = plot.RenderManager.LastRender;
        var source = (IDataSource)signal.Data;
        Coordinates at = new(1, SharedShortFormCases.Value);
        var x = plot.Axes.Bottom;

        await Assert.That(DataSourceUtilities.GetNearest(source, at, render, SharedShortFormCases.Size, x)).IsEqualTo(DataSourceUtilities.GetNearest(
            source,
            at,
            render,
            SharedShortFormCases.Size,
            x,
            null));
        await Assert.That(DataSourceUtilities.GetNearestSmart(source, at, render, SharedShortFormCases.Size, x)).IsEqualTo(DataSourceUtilities.GetNearestSmart(
            source,
            at,
            render,
            SharedShortFormCases.Size,
            x,
            null));
        await Assert.That(DataSourceUtilities.GetNearestFast(source, at, render, SharedShortFormCases.Size, x)).IsEqualTo(DataSourceUtilities.GetNearestFast(
            source,
            at,
            render,
            SharedShortFormCases.Size,
            x,
            null));
    }
}
