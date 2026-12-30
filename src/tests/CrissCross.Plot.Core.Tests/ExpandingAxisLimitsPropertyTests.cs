// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.ValueEqualityCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ExpandingAxisLimits</c>.</summary>
public sealed class ExpandingAxisLimitsPropertyTests
{
    /// <summary>Checks growing limits hold everything given to them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task GrowingLimits_HoldWhatTheyAreGiven()
    {
        var checks = PropertyCheck.Holds(CoordinateMathCases.Numbers, static n =>
        {
            var expected = new AxisLimits(Math.Min(n.Third, n.First), Math.Max(n.Third, n.First), Math.Min(n.Fourth, n.Second), Math.Max(n.Fourth, n.Second));
            Coordinates[] points = [new(n.Third, n.Fourth), new(n.First, n.Second)];
            var byPoint = new ExpandingAxisLimits();
            byPoint = byPoint.Including(points[0]);
            byPoint = byPoint.Including(points[1].X, points[1].Y);
            var byList = new ExpandingAxisLimits();
            byList = byList.Including(points);
            var bySolid = new ExpandingAxisLimits();
            bySolid = bySolid.Including([new Coordinates3d(n.Third, n.Fourth, 0), new Coordinates3d(n.First, n.Second, 0)]);
            var byRect = new ExpandingAxisLimits();
            byRect = byRect.Including(new CoordinateRect(points[0], points[1]));
            var byLimits = new ExpandingAxisLimits(expected);
            byLimits = byLimits.Including(double.NaN, double.NaN);
            var set = new ExpandingAxisLimits();
            set = set.WithX(expected.Left, expected.Right);
            set = set.WithY(expected.Bottom, expected.Top);
            var empty = new ExpandingAxisLimits();
            var same = byPoint == byList && byPoint != empty && byPoint == expected && empty != expected
                && bySolid == expected && byRect == expected && byLimits == expected && set.AxisLimits == expected;
            return same && CoordinateMathCases.Measures(set, expected);
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(new ExpandingAxisLimits().IsReal).IsFalse();
    }

    /// <summary>Checks growing limits take in everything they are given, from points, limits and plot items.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExpandingLimits_TakeInEverything()
    {
        var checks = PropertyCheck.Holds(Gen.Select(GeometryModelCases.Four, GeometryModelCases.Four, Drawn.Of), static input =>
        {
            var ((a, b, w, h), (c, d, v, g)) = input;
            var first = new AxisLimits(a, a + w, b, b + h);
            AxisLimits second = new(c, c + v, d, d + g);
            var grown = new ExpandingAxisLimits(first);
            var partly = new ExpandingAxisLimits();
            var unreal = !partly.IsRealX && !partly.IsRealY;
            partly = partly.IncludingX(a);
            partly = partly.IncludingY(b);
            var point = partly.IsRealX && partly.IsRealY && !partly.HasArea;
            partly = partly.IncludingX(first);
            partly = partly.IncludingY(first);
            partly = partly.IncludingX(second);
            partly = partly.IncludingY(second);
            grown = grown.Including(second);
            using var plot = new Plot();
            IPlottable[] items = [plot.Add.Marker(a, b), plot.Add.Marker(c, d)];
            var fromItems = new ExpandingAxisLimits(items);
            var one = new ExpandingAxisLimits();
            one = one.Including(items[0]);
            one = one.Including((double)c, d);
            var expected = new AxisLimits(Math.Min(a, c), Math.Max(a + w, c + v), Math.Min(b, d), Math.Max(b + h, d + g));
            var corners = new AxisLimits(Math.Min(a, c), Math.Max(a, c), Math.Min(b, d), Math.Max(b, d));
            return unreal && point
                && grown.AxisLimits.Equals(expected)
                && partly.AxisLimits.Equals(expected)
                && fromItems.AxisLimits.Equals(corners)
                && one.AxisLimits.Equals(corners)
                && grown.Equals((object)partly)
                && grown.GetHashCode() == partly.GetHashCode()
                && new AxisLimits(items).Equals(corners);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks growing limits can be compared with fixed limits, and are never equal to nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExpandingLimits_CompareWithFixedLimits()
    {
        var checks = PropertyCheck.Holds(ValueEqualityCases.Pairs(ValueEqualityCases.Fifth), static pair =>
        {
            var expanding = CreateExpanding(pair.First);
            AxisLimits limits = new(pair.Second[0], pair.Second[1], pair.Second[ValueEqualityCases.Third], pair.Second[Fourth]);
            var expected = pair.First.AsSpan().SequenceEqual(pair.Second);
            return expanding.Equals(limits) == expected && expanding == limits == expected && expanding != limits != expected;
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(default(ExpandingAxisLimits)).IsEqualTo(default(ExpandingAxisLimits));
    }
}
