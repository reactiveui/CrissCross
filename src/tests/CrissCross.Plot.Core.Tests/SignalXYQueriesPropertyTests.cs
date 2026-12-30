// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <see cref="SignalXYQueries"/>.</summary>
public class SignalXYQueriesPropertyTests
{
    /// <summary>Checks every value read through a view follows from the stored point, the scale, the offset and the turn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Values_FollowTheView()
    {
        var number = Gen.Int[-1000, 1000];
        var inputs = Gen.Select(
            Gen.Select(number, number, Drawn.Of),
            Gen.Select(number, number, number, number, Drawn.Of),
            Gen.Bool,
            Gen.Int[0, 3],
            Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var ((x, y), (xScale, yScale, xOffset, yOffset), rotated, last) = input;
            DoubleArrayPoints points = new([x], [y]);
            var view = new SignalXYView(rotated, xOffset, yOffset, xScale, yScale, 0, last);
            Coordinates scaled = new((x * (double)xScale) + xOffset, (y * (double)yScale) + yOffset);
            var (across, up) = rotated ? Drawn.Of((double)y, (double)x) : Drawn.Of<double, double>(x, y);
            var (acrossScaled, upScaled) = rotated ? Drawn.Of(scaled.Y, scaled.X) : Drawn.Of(scaled.X, scaled.Y);

            return SignalXYQueries.LastShownIndex(view, points.Count) == 0
                && SignalXYQueries.Coordinate(points, 0) == new Coordinates(x, y)
                && SignalXYQueries.ScaledCoordinate(points, view, 0) == scaled
                && SignalXYQueries.AcrossValue(points, view, 0).CompareTo(across) == 0
                && SignalXYQueries.UpValue(points, view, 0).CompareTo(up) == 0
                && SignalXYQueries.AcrossValueScaled(points, view, 0).CompareTo(acrossScaled) == 0
                && SignalXYQueries.UpValueScaled(points, view, 0).CompareTo(upScaled) == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
