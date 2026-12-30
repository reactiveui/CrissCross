// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Coordinates</c>.</summary>
public sealed partial class CoordinatesPropertyTests
{
    /// <summary>Checks points add, move, turn over and measure as plain arithmetic does.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task AddAndDistance_MatchPlainArithmetic()
    {
        var checks = PropertyCheck.Holds(Gen.Select(PrimitiveInputs.Whole, PrimitiveInputs.Whole, PrimitiveInputs.Whole, PrimitiveInputs.Whole, Drawn.Of), static input =>
        {
            var (x, y, a, b) = input;
            Coordinates point = new(x, y);
            Coordinates other = new(a, b);
            var (first, second) = point;
            var squared = ((x - a) * (double)(x - a)) + ((y - b) * (double)(y - b));
            var moved = point.WithDelta(a, b);
            var box = point.ToRect(Math.Abs(a), Math.Abs(b));
            return first.CompareTo(x) == 0 && second.CompareTo(y) == 0
                && point + other == moved && Coordinates.Add(point, other) == moved
                && point.Rotated == new Coordinates(point.Y, point.X)
                && point.DistanceSquared(other).CompareTo(squared) == 0
                && point.Distance(other).CompareTo(Math.Sqrt(squared)) == 0
                && box.Left.CompareTo(x - Math.Abs((double)a)) == 0 && box.Right.CompareTo(x + Math.Abs((double)a)) == 0
                && box.Bottom.CompareTo(y - Math.Abs((double)b)) == 0 && box.Top.CompareTo(y + Math.Abs((double)b)) == 0
                && point.ToString() == $"Coordinates {{ X = {point.X}, Y = {point.Y} }}";
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks points are equal by both parts, and only real when both parts are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EqualsAndAreReal_FollowBothParts()
    {
        var checks = PropertyCheck.Holds(Gen.Select(PrimitiveInputs.Numbers, PrimitiveInputs.Numbers, Drawn.Of), static input =>
        {
            var (x, y) = input;
            Coordinates point = new(x, y);
            Coordinates same = new(x, y);
            var real = float.IsFinite(x) && float.IsFinite(y);
            return point == same && (point != same).Equals(false) && point.Equals((object)same) && point.GetHashCode() == same.GetHashCode()
                && !point.Equals((object)x)
                && point.AreReal == real
                && !Coordinates.NaN.AreReal && !Coordinates.Infinity.AreReal
                && Coordinates.Zero == Coordinates.Origin && Coordinates.Zero == new Coordinates(0, 0);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks zipping pairs the arrays up in order and refuses arrays of different lengths.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Zip_PairsEqualLengthsAndRefusesOthers()
    {
        var values = Gen.Int[0, 100].Select(static value => (double)value).Array[0, 8];
        var checks = PropertyCheck.Holds(Gen.Select(values, values, Drawn.Of), static input =>
        {
            var (xs, ys) = input;
            try
            {
                var points = Coordinates.Zip(xs, ys);
                var paired = xs.Length == ys.Length && points.Length == xs.Length;
                for (var i = 0; paired && i < points.Length; i++)
                {
                    paired = points[i] == new Coordinates(xs[i], ys[i]);
                }

                return paired;
            }
            catch (ArgumentException)
            {
                return xs.Length != ys.Length;
            }
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
