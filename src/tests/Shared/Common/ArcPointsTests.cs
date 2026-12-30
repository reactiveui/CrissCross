// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="ArcPoints"/>.</summary>
public sealed class ArcPointsTests
{
    /// <summary>The radius used by the point tests.</summary>
    private const double Radius = 10D;

    /// <summary>How far a computed coordinate may be from the expected one.</summary>
    private const double Tolerance = 1e-9;

    /// <summary>Checks the quarter points, with angles measured from the top.</summary>
    /// <param name="angle">The angle.</param>
    /// <param name="counterClockwise">The direction.</param>
    /// <param name="x">The expected x.</param>
    /// <param name="y">The expected y.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0D, false, 10D, 0D)]
    [Arguments(90D, false, 20D, 10D)]
    [Arguments(180D, false, 10D, 20D)]
    [Arguments(90D, true, 0D, 10D)]
    [Arguments(-90D, true, 20D, 10D)]
    public async Task At_StartsAtTheTop(double angle, bool counterClockwise, double x, double y)
    {
        var point = ArcPoints.At(angle, counterClockwise, Radius, Radius);

        await Assert.That(point.X).IsEqualTo(x).Within(Tolerance);
        await Assert.That(point.Y).IsEqualTo(y).Within(Tolerance);
    }

    /// <summary>Checks an arc is large only past half a turn, in either order of the angles.</summary>
    /// <param name="start">The start angle.</param>
    /// <param name="end">The end angle.</param>
    /// <param name="expected">Whether the arc is large.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0D, 180D, false)]
    [Arguments(0D, 181D, true)]
    [Arguments(270D, 0D, true)]
    public async Task IsLarge_IsPastHalfATurn(double start, double end, bool expected) =>
        await Assert.That(ArcPoints.IsLarge(start, end)).IsEqualTo(expected);
}
