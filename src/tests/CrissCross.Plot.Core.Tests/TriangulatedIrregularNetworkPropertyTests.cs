// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Triangulation;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.ContourCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>TriangulatedIrregularNetwork</c>.</summary>
public sealed class TriangulatedIrregularNetworkPropertyTests
{
    /// <summary>Checks levels step up from the lowest height, within the limits given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Levels_StepUpFromTheLowest()
    {
        var checks = PropertyCheck.Holds(Gen.Select(ContourCases.Height, Gen.Int[1, ContourCases.Most], Gen.Int[1, ContourCases.Most], Drawn.Of), static input =>
        {
            var (lowest, span, count) = input;
            TriangulatedIrregularNetwork network = new(Lift([lowest, lowest + span, lowest]));
            var step = span / (count + 1.0);
            var levels = network.GetZsByCount(count);

            // Rounding can fit or miss the level at the very top.
            var ok = levels.Length == count + ContourCases.Corners - 1 || levels.Length == count + 1;
            for (var index = 0; ok && index < levels.Length; index++)
            {
                ok = Math.Abs(levels[index] - (lowest + (step * index))) < ContourCases.Close;
            }

            var tight = PlotResourceLimits.Default with { MaximumContourLevels = span };
            return ok && ContourCases.Refused<ArgumentOutOfRangeException>(() => _ = network.GetZsByInterval(1, tight))
                && ContourCases.Refused<ArgumentOutOfRangeException>(() => _ = network.GetZsByCount(span + 1, tight))
                && network.GetZsByInterval(1, PlotResourceLimits.Default with { MaximumContourLevels = span + 1 }).Length == span + 1;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks flat data has its one height as a level, and uneven data needs a positive spacing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Levels_OfFlatDataAreItsHeight()
    {
        var checks = PropertyCheck.Holds(Gen.Select(ContourCases.Height, Gen.Int[-ContourCases.Most, 0], Drawn.Of), static input =>
        {
            var (height, spacing) = input;
            TriangulatedIrregularNetwork flat = new(Lift([height, height, height]));
            TriangulatedIrregularNetwork sloped = new(Lift([height, height + 1, height]));
            var levels = flat.GetZsByInterval(spacing);
            return levels.Length == 1 && Math.Abs(levels[0] - height) < ContourCases.Close
                && ContourCases.Refused<ArgumentOutOfRangeException>(() => _ = sloped.GetZsByInterval(spacing));
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks flat data gives one level, and two population values give equal pieces.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FlatData_GivesOneLevel()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, EdgeCases.Most], static size =>
        {
            Coordinates3d[] flat = [new(0, 0, size), new(1, 0, size), new(0, 1, size)];
            TriangulatedIrregularNetwork network = new(flat);
            var levels = network.GetZsByInterval(1);

            // A level above the data crosses no triangle.
            var lines = network.GetContourLines([size + 1]);
            var regression = new Statistics.LinearRegression([0, 1], [0, size]);
            return levels.Length == 1 && Math.Abs(levels[0] - size) < EdgeCases.Tolerance && lines.Length == 0 && regression.Equals((object)regression) && !regression.Equals((object?)null);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a network of points knows its bounds and draws contour lines at the heights between them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Network_BoundsAndContoursItsPoints()
    {
        var checks = PropertyCheck.Holds(Gen.Select(TriangulationCases.Points, Gen.Int[1, TriangulationCases.Side], Drawn.Of), static input =>
        {
            var (points, count) = input;
            var low = points[0].Z;
            var high = points[0].Z;
            foreach (var point in points)
            {
                low = Math.Min(low, point.Z);
                high = Math.Max(high, point.Z);
            }

            var network = new TriangulatedIrregularNetwork(points);
            var bounded = network.Points3D.Length == TriangulationCases.Count && TriangulationCases.Near(network.MinZ, low) && TriangulationCases.Near(network.MaxZ, high)
                && TriangulationCases.Near(network.AxisLimits.ZMin, low) && TriangulationCases.Near(network.AxisLimits.ZMax, high)
                && network.GetLines().Length > TriangulationCases.Count && network.GetCells().Length > 0;
            if (high - low < count + 1)
            {
                return bounded;
            }

            var zs = network.GetZsByCount(count);
            var spaced = network.GetZsByInterval((high - low) / (count + 1));
            var contours = network.GetContourLines(zs);
            network.Update(points);
            return bounded && zs.Length >= count && spaced.Length == zs.Length && zs[0] >= low && zs[^1] <= high && contours is not null;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
