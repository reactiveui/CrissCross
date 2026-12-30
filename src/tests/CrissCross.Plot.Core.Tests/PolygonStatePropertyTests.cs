// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="PolygonState"/> through the polygon that changes it.</summary>
public sealed class PolygonStatePropertyTests
{
    /// <summary>The most points or changes.</summary>
    private const int Most = 5;

    /// <summary>Checks each change of points replaces the points, the limits and the empty mark together.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateCoordinates_ReplacesEveryValue()
    {
        var coordinate = Gen.Int[-99, 99];
        var shapes = Gen.Select(coordinate, coordinate, Drawn.Of).Array[0, Most].Array[1, Most];

        var checks = PropertyCheck.Holds(shapes, static run =>
        {
            var polygon = Polygon.Empty;
            var before = new PolygonState(polygon.GetAxisLimits(), polygon.Coordinates, polygon.IsEmpty);
            return before.IsEmpty && before.Coordinates.Length == 0 && Array.TrueForAll(run, shape =>
            {
                var points = Array.ConvertAll(shape, static point => new Coordinates(point.First, point.Second));
                var expected = AxisLimits.NoLimits;
                foreach (var point in points)
                {
                    expected = expected.Expanded(point);
                }

                polygon.UpdateCoordinates(points);
                var limits = polygon.GetAxisLimits();
                return ReferenceEquals(polygon.Coordinates, points)
                    && polygon.IsEmpty == (points.Length == 0)
                    && (points.Length == 0 || limits == expected);
            });
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
