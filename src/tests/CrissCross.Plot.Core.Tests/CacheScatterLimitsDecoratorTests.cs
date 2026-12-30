// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks which limits a cache of scatter limits gives.</summary>
public sealed class CacheScatterLimitsDecoratorTests
{
    /// <summary>The horizontal end of the data.</summary>
    private const double Across = 3;

    /// <summary>The vertical end of the data.</summary>
    private const double Up = 7;

    /// <summary>Checks limits that are not known yet come from the source, in the asked direction.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Known_AsksTheSourceForTheDirection()
    {
        ScatterSourceCoordinatesArray source = new([new(0, 0), new(Across, Up)]);

        var horizontal = CacheScatterLimitsDecorator.Known(CoordinateRange.NotSet, source, true);
        var vertical = CacheScatterLimitsDecorator.Known(CoordinateRange.NotSet, source, false);

        await Assert.That(horizontal).IsEqualTo(new(0, Across));
        await Assert.That(vertical).IsEqualTo(new(0, Up));
    }

    /// <summary>Checks known limits are kept, without asking the source.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Known_KeepsKnownLimits()
    {
        ScatterSourceCoordinatesArray source = new([new(0, 0), new(Across, Up)]);
        CoordinateRange cached = new(Up, Across);

        await Assert.That(CacheScatterLimitsDecorator.Known(cached, source, true)).IsEqualTo(cached);
    }

    /// <summary>Checks the remembered limits are asked for once, and the nearest point comes from the source.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RememberedLimits_DoNotReadThePointsAgain()
    {
        Coordinates[] points = [new(0, 0), new(1, 1)];
        var source = new ScatterSourceCoordinatesArray(points);
        var cache = new CacheScatterLimitsDecorator(source);
        var before = Drawn.Of(cache.GetLimits(), cache.GetLimitsX(), cache.GetLimitsY());

        points[1] = new(DataSourceCases.Maximum, DataSourceCases.Maximum);
        using var plot = new Plot();
        plot.RenderInMemory();
        var details = plot.LastRender;

        await Assert.That(Drawn.Of(cache.GetLimits(), cache.GetLimitsX(), cache.GetLimitsY())).IsEqualTo(before);
        await Assert.That(cache.GetNearest(points[1], details)).IsEqualTo(source.GetNearest(points[1], details));
        await Assert.That(cache.GetNearestX(points[1], details)).IsEqualTo(source.GetNearestX(points[1], details));
    }
}
