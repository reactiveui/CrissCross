// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>AxisLimits3d</c>.</summary>
public sealed class AxisLimits3dPropertyTests
{
    /// <summary>Checks the limits of points in space are their smallest and largest parts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SpaceLimits_CoverEveryPoint()
    {
        var checks = PropertyCheck.Holds(GeometryModelCases.Four.Array[1, GeometryModelCases.Largest / GeometryModelCases.Two], static input =>
        {
            var points = Array.ConvertAll(input, static p => new Coordinates3d(p.First, p.Second, p.Third));
            var limits = AxisLimits3d.FromPoints(points);
            var ok = true;
            foreach (var point in points)
            {
                ok &= point.X >= limits.XMin && point.X <= limits.XMax
                    && point.Y >= limits.YMin && point.Y <= limits.YMax
                    && point.Z >= limits.ZMin && point.Z <= limits.ZMax;
            }

            AxisLimits flat = new(limits.XMin, limits.XMax, limits.YMin, limits.YMax);
            return ok
                && Array.Exists([.. points], point => GeometryModelCases.Near(point.X, limits.XMin)) && Array.Exists([.. points], point => GeometryModelCases.Near(point.Z, limits.ZMax))
                && limits.AxisLimits2d.Equals(flat);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks three-dimensional limits compare by all six edges.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Limits3d_CompareByEdges()
    {
        var checks = PropertyCheck.Holds(ValueCases.Numbers, static input =>
        {
            var (a, b, c, d) = input;
            Coordinates3d[] points = [new(a, b, c), new(d, a, b)];
            var first = AxisLimits3d.FromPoints(points);
            var same = AxisLimits3d.FromPoints(points);
            var wider = AxisLimits3d.FromPoints([.. points, new(-1, -1, -1)]);
            return first == same && first.Equals(same) && first.Equals((object)same) && first.GetHashCode() == same.GetHashCode()
                && first != wider && !first.Equals(wider) && !first.Equals((object?)null);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
