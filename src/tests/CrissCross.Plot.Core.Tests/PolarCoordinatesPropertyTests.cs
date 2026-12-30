// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>PolarCoordinates</c>.</summary>
public sealed class PolarCoordinatesPropertyTests
{
    /// <summary>Checks polar positions and cartesian positions turn into each other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task PolarPositions_TurnIntoCartesianOnes()
    {
        var checks = PropertyCheck.Holds(CoordinateMathCases.Numbers, static n =>
        {
            var polar = new PolarCoordinates(n.First, Angle.FromDegrees(n.Third));
            var origin = new Coordinates(n.Third, n.Fourth);
            var point = polar.ToCartesian(origin);
            var back = PolarCoordinates.FromCartesian(point, origin);
            var plain = polar.ToCartesian();
            return CoordinateMathCases.Near(point.X, n.Third + (n.First * Math.Cos(double.DegreesToRadians(n.Third))))
                && CoordinateMathCases.Near(point.Y, n.Fourth + (n.First * Math.Sin(double.DegreesToRadians(n.Third))))
                && CoordinateMathCases.Near(back.Radius, n.First) && CoordinateMathCases.Near(Math.IEEERemainder(back.Angle.Degrees - n.Third, CoordinateMathCases.Circle), 0)
                && CoordinateMathCases.Near(PolarCoordinates.FromCartesian(plain).Radius, n.First)
                && polar.WithRadius(n.Second) == new PolarCoordinates(n.Second, polar.Angle)
                && polar.WithAngle(Angle.FromDegrees(n.Fourth)) == new PolarCoordinates(n.First, Angle.FromDegrees(n.Fourth))
                && polar.WithAngleDegrees(n.Fourth) == polar.WithAngle(Angle.FromDegrees(n.Fourth)) && polar.WithAngleRadians(n.Fourth) == polar.WithAngle(Angle.FromRadians(n.Fourth))
                && polar.Equals((object)new PolarCoordinates(n.First, Angle.FromDegrees(n.Third))) && polar != new PolarCoordinates(n.First + 1, Angle.FromDegrees(n.Third))
                && polar.GetHashCode() == new PolarCoordinates(n.First, Angle.FromDegrees(n.Third)).GetHashCode() && polar.ToString().Contains("Radius", StringComparison.Ordinal);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
