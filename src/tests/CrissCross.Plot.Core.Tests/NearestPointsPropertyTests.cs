// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="NearestPoints"/> finds what looking at each point finds.</summary>
public sealed class NearestPointsPropertyTests
{
    /// <summary>The most points, which is enough for several vectors and a part of one.</summary>
    private const int Most = 70;

    /// <summary>The furthest a value is from zero. It is small, so points are often equally near.</summary>
    private const int Reach = 6;

    /// <summary>One value in this many is missing or infinite.</summary>
    private const int OddEvery = 40;

    /// <summary>The values that are missing or infinite.</summary>
    private static readonly double[] _odd = [double.NaN, double.PositiveInfinity, double.NegativeInfinity];

    /// <summary>Gets values, a few of which are missing or infinite.</summary>
    private static Gen<double[]> Values { get; } =
        Gen.Select(Gen.Int[-Reach, Reach], Gen.Int[0, OddEvery], static (value, odd) => odd < _odd.Length ? _odd[odd] : value).Array[0, Most];

    /// <summary>Checks the place and distance, with values that are scaled and moved.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IndexOf_MatchesLookingAtEach()
    {
        var number = Gen.Int[-Reach, Reach];
        var checks = PropertyCheck.Holds(Gen.Select(Values, Values, number, number, number, Drawn.Of), static input =>
        {
            var (first, second, at, scale, offset) = input;
            var count = Math.Min(first.Length, second.Length);
            var xs = first.AsSpan(0, count);
            var ys = second.AsSpan(0, count);
            PointDistance measure = new(new(at, -at), scale, offset, new(scale, offset, offset, scale));
            var nearest = -1;
            var best = double.PositiveInfinity;
            for (var index = 0; index < count; index++)
            {
                var distance = measure.SquaredTo(xs[index], ys[index]);
                var isNearer = distance < best;
                best = isNearer ? distance : best;
                nearest = isNearer ? index : nearest;
            }

            return NearestPoints.IndexOf(xs, ys, in measure, out var squared) == nearest && squared.CompareTo(best) == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a scatter of two arrays finds the point that the same points held as coordinates give.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScatterOfArrays_FindsWhatCoordinatesFind()
    {
        var finite = Gen.Int[-Reach, Reach].Select(static value => (double)value).Array[1, Most];
        var checks = PropertyCheck.Holds(Gen.Select(finite, finite, Gen.Int[1, Reach], Gen.Int[-Reach, Reach], Drawn.Of), static input =>
        {
            var (first, second, scale, offset) = input;
            var count = Math.Min(first.Length, second.Length);
            var xs = first[..count];
            var ys = second[..count];
            using Plot plot = new();
            _ = plot.GetImage(Reach * Most, Reach * Most);
            Scatter arrays = new(new ScatterSourceDoubleArray(xs, ys)) { ScaleX = scale, OffsetY = offset };
            var held = new Coordinates[count];
            for (var index = 0; index < count; index++)
            {
                held[index] = new(xs[index], ys[index]);
            }

            Scatter points = new(new ScatterSourceCoordinatesArray(held)) { ScaleX = scale, OffsetY = offset };
            arrays.Axes = new Axes { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left };
            points.Axes = arrays.Axes;
            var pointer = new Coordinates(offset, scale);

            return arrays.GetNearest(pointer, plot.LastRender, float.MaxValue) == points.GetNearest(pointer, plot.LastRender, float.MaxValue);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
