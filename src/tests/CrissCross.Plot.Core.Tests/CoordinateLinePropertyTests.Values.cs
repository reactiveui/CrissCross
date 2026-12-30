// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>CoordinateLine</c>.</summary>
public sealed partial class CoordinateLinePropertyTests
{
    /// <summary>The degrees in half a turn.</summary>
    private const double HalfTurn = 180;

    /// <summary>The ends of a line.</summary>
    private const int Ends = 2;

    /// <summary>Checks the bounds, direction and equality of a line against its ends.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task BoundingBoxAndReversed_FollowTheEnds()
    {
        var checks = PropertyCheck.Holds(Gen.Select(PrimitiveInputs.Whole, PrimitiveInputs.Whole, PrimitiveInputs.Whole, PrimitiveInputs.Whole, Drawn.Of), static input =>
        {
            var (x1, y1, x2, y2) = input;
            CoordinateLine line = new(x1, y1, x2, y2);
            CoordinateLine same = new(new Coordinates(x1, y1), new Coordinates(x2, y2));
            var back = line.Reversed();
            var box = line.BoundingBox();
            var degrees = x1.CompareTo(x2) == 0 ? double.NaN : Math.Atan((y2 - (double)y1) / (x2 - (double)x1)) * (HalfTurn / Math.PI);
            return line == same && line.Equals((object)same) && line.GetHashCode() == same.GetHashCode() && !line.Equals((object)x1)
                && line != line.WithDelta(1, 0)
                && back.Start == line.End && back.End == line.Start
                && line.Center == new Coordinates((x1 + (double)x2) / Ends, (y1 + (double)y2) / Ends)
                && line.Length.CompareTo((float)Math.Sqrt(((x2 - (double)x1) * (x2 - (double)x1)) + ((y2 - (double)y1) * (y2 - (double)y1)))) == 0
                && box.Left.CompareTo(Math.Min(x1, x2)) == 0 && box.Right.CompareTo(Math.Max(x1, x2)) == 0
                && box.Bottom.CompareTo(Math.Min(y1, y2)) == 0 && box.Top.CompareTo(Math.Max(y1, y2)) == 0
                && line.SlopeDegrees.CompareTo(degrees) == 0
                && line.ToString() == $"CoordinateLine from ({line.X1}, {line.Y1}) to ({line.X2}, {line.Y2})";
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a line stretched over a rectangle reaches its sides and keeps the same line.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExtendTo_ReachesTheSidesOfTheRectangle()
    {
        var checks = PropertyCheck.Holds(Gen.Select(PrimitiveInputs.Whole, PrimitiveInputs.Whole, PrimitiveInputs.Whole, PrimitiveInputs.Whole, Drawn.Of), static input =>
        {
            var (x1, y1, x2, y2) = input;
            CoordinateLine line = new(x1, y1, x2, y2);
            CoordinateRect rect = new(x1 - 1, x2 + 1, y1 - 1, y2 + 1);
            var extended = line.ExtendTo(rect);
            return y1.CompareTo(y2) == 0
                ? extended.X1.CompareTo(rect.Left) == 0 && extended.X2.CompareTo(rect.Right) == 0 && extended.Y1.CompareTo(y1) == 0 && extended.Y2.CompareTo(y1) == 0
                : extended.Y1.CompareTo(rect.Bottom) == 0 && extended.Y2.CompareTo(rect.Top) == 0
                    && extended.X1.CompareTo(line.X(rect.Bottom)) == 0 && extended.X2.CompareTo(line.X(rect.Top)) == 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
