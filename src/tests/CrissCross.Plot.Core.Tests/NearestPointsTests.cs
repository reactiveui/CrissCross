// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Compat;
using CrissCross.Plot.DataSources;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests for <see cref="NearestPoints"/> and the steps it is built on.</summary>
public sealed class NearestPointsTests
{
    /// <summary>The number of points after a whole group.</summary>
    private const int Most = 20;

    /// <summary>Where the first of the two nearest points is.</summary>
    private const int FirstNear = 2;

    /// <summary>How far the nearest points are.</summary>
    private const double Near = 3;

    /// <summary>A value farther than any other.</summary>
    private const double Far = 9;

    /// <summary>A measure with one pixel for one unit, from the origin.</summary>
    private static readonly PointDistance _fromOrigin = new(new(0, 0), 1, 1, PointScale.None);

    /// <summary>Checks no points have no nearest one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IndexOf_NoPoints_FindsNone()
    {
        var found = NearestPoints.IndexOf([], [], in _fromOrigin, out var squared);

        await Assert.That(found).IsLessThan(0);
        await Assert.That(squared).IsEqualTo(double.PositiveInfinity);
    }

    /// <summary>Checks points without a distance are not found.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IndexOf_OnlyMissingValues_FindsNone()
    {
        double[] missing = [double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN];

        var found = NearestPoints.IndexOf(missing, missing, in _fromOrigin, out _);

        await Assert.That(found).IsLessThan(0);
    }

    /// <summary>Checks the first of equally near points wins, wherever the second is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IndexOf_EquallyNearPoints_FindsTheFirst()
    {
        var xs = new double[DistanceLanes.GroupLength + Most];
        Array.Fill(xs, Far);
        xs[FirstNear] = Near;
        xs[^FirstNear] = Near;
        var ys = new double[xs.Length];

        var found = NearestPoints.IndexOf(xs, ys, in _fromOrigin, out var squared);

        await Assert.That(found).IsEqualTo(FirstNear);
        await Assert.That(squared).IsEqualTo(Near * Near);
    }

    /// <summary>Checks no group of farther points is stopped at.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SkipFarther_NothingNearer_ReachesTheTail()
    {
        var whole = DistanceLanes.GroupLength + DistanceLanes.GroupLength;
        var far = new double[whole + 1];
        Array.Fill(far, Far);

        var place = DistanceLanes.SkipFarther(far, far, 0, in _fromOrigin, 1);

        await Assert.That(place).IsEqualTo(whole);
    }
}
