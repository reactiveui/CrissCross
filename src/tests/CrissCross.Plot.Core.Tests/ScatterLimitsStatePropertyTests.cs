// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="ScatterLimitsState"/> and the order in which <see cref="CacheScatterLimitsDecorator"/> fills it.</summary>
public sealed class ScatterLimitsStatePropertyTests
{
    /// <summary>The number of different reads.</summary>
    private const int Reads = 3;

    /// <summary>The most reads in one run.</summary>
    private const int MostReads = 8;

    /// <summary>The most points in a source.</summary>
    private const int MostPoints = 6;

    /// <summary>Checks that reads in any order each give the source's own limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Reads_InAnyOrder_GiveTheSourceLimits()
    {
        var coordinate = Gen.Int[-9, 9].Select(static value => (double)value);
        var input = Gen.Select(
            Gen.Select(coordinate, coordinate, Drawn.Of).Array[1, MostPoints],
            Gen.Int[0, Reads - 1].Array[1, MostReads],
            Drawn.Of);

        var checks = PropertyCheck.Holds(input, static run =>
        {
            var (points, reads) = run;
            var source = new ScatterSourceCoordinatesList([.. Array.ConvertAll(points, static point => new Coordinates(point.First, point.Second))]);
            var cached = new CacheScatterLimitsDecorator(source);
            return Array.TrueForAll(reads, read => read switch
            {
                0 => cached.GetLimits() == source.GetLimits(),
                1 => cached.GetLimitsX() == source.GetLimitsX(),
                _ => cached.GetLimitsY() == source.GetLimitsY(),
            });
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks that setting one range leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task With_KeepsTheOtherValues()
    {
        var value = Gen.Double[-1e6, 1e6];
        var checks = PropertyCheck.Holds(Gen.Select(value, value, value, value, Drawn.Of), static run =>
        {
            var x = new CoordinateRange(run.First, run.Second);
            var y = new CoordinateRange(run.Third, run.Fourth);
            var state = ScatterLimitsState.Empty with { X = x };
            var both = state with { Y = y };
            var all = both with { Both = new AxisLimits(x, y) };
            return state.Y.Equals(CoordinateRange.NotSet) && state.Both is null
                && both.X.Equals(x) && both.Both is null
                && all.X.Equals(x) && all.Y.Equals(y);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
