// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SourceCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the limits a cache of scatter limits gives for any data.</summary>
public sealed partial class CacheScatterLimitsDecoratorPropertyTests
{
    /// <summary>The largest coordinate.</summary>
    private const int Maximum = 1000;

    /// <summary>Checks unknown limits are the limits of the source and known ones never change.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Known_IsTheCacheOrElseTheSource()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[-Maximum, Maximum], Gen.Int[-Maximum, Maximum], Gen.Bool, Drawn.Of), static input =>
        {
            var (first, second, isHorizontal) = input;
            ScatterSourceCoordinatesArray source = new([new(first, second), new(second, first)]);
            var expected = isHorizontal ? source.GetLimitsX() : source.GetLimitsY();
            CoordinateRange cached = new(first, second);

            return CacheScatterLimitsDecorator.Known(CoordinateRange.NotSet, source, isHorizontal) == expected
                && CacheScatterLimitsDecorator.Known(cached, source, isHorizontal) == cached;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks sources of points give the points shown, their extremes and the nearest of them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointSources_AnswerLikeTheirArrays()
    {
        var details = Details();
        var checks = PropertyCheck.Holds(Gen.Select(SourceCases.SamplePoints, SourceCases.SampleSearch, Gen.Int[0, ScatterKinds - 1], Gen.Bool, Drawn.Of), input =>
        {
            var (points, search, kind, sorted) = input;
            if (sorted)
            {
                Array.Sort(points, static (one, other) => one.First.CompareTo(other.First));
            }

            var (min, max) = SourceCases.Shown(points.Length, search.Fourth, search.Fifth);
            var source = SourceCases.Points(kind, points);
            source.MinRenderIndex = min;
            source.MaxRenderIndex = max;
            var shown = new Drawn<double, double>[max - min + 1];
            for (var index = 0; index < shown.Length; index++)
            {
                shown[index] = Drawn.Of<double, double>(points[min + index].First, points[min + index].Second);
            }

            var drawn = source.GetScatterPoints();
            var same = drawn.Count == shown.Length;
            for (var index = 0; same && index < shown.Length; index++)
            {
                same = drawn[index] == new Coordinates(shown[index].First, shown[index].Second);
            }

            var limits = source.GetLimits();
            var (left, right, bottom, top) = SourceCases.Extremes(shown);
            return same
                && Exact(limits, left, right, bottom, top)
                && source.GetLimitsX() == new CoordinateRange(left, right)
                && source.GetLimitsY() == new CoordinateRange(bottom, top)
                && SourceCases.Nearest((IGetNearest)source, shown, min, search, details);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
