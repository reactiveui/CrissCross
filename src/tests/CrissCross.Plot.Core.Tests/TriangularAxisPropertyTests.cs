// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>TriangularAxis</c>.</summary>
public sealed partial class TriangularAxisPropertyTests
{
    /// <summary>Checks shares that add to one land inside the triangle, and others are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Triangle_PlacesShares()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, BracketAndTriangleCases.Parts], Gen.Int[0, BracketAndTriangleCases.Parts], Gen.Bool, Drawn.Of), static input =>
        {
            var (first, second, clockwise) = input;
            var axis = new TriangularAxis(clockwise);
            var bottom = first / (double)BracketAndTriangleCases.Parts;
            var left = Math.Min(second, BracketAndTriangleCases.Parts - first) / (double)BracketAndTriangleCases.Parts;
            var right = 1 - bottom - left;
            var point = axis.GetCoordinates(bottom, left, right);
            var (along, up) = clockwise ? Drawn.Of(right, left) : Drawn.Of(bottom, right);
            var expected = new Coordinates((along + along + up) * BracketAndTriangleCases.Half, Math.Sqrt(BracketAndTriangleCases.Three) * BracketAndTriangleCases.Half * up);
            var plain = axis.GetCoordinates(bottom, left);
            var edges = Math.Abs(plain.X - axis.Bottom.GetCoordinates(bottom).X) < BracketAndTriangleCases.Tolerance
                && Math.Abs(plain.Y - axis.Left.GetCoordinates(left).Y) < BracketAndTriangleCases.Tolerance;
            try
            {
                _ = axis.GetCoordinates(bottom + 1, left, right);
                return false;
            }
            catch (ArgumentException)
            {
                return edges && point.Distance(expected) < BracketAndTriangleCases.Tolerance;
            }
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a triangle axis leaves the share of its view that its padding asks for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TriangularAxis_PaddingWidensItsLimits()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, PlottablePlacementCases.Span], static tenths =>
        {
            var axis = new TriangularAxis(true) { Padding = 0 };
            var bare = axis.GetAxisLimits();
            axis.Padding = tenths / PlottablePlacementCases.Tenth;
            var padded = axis.GetAxisLimits();
            var share = 1 - (tenths / PlottablePlacementCases.Tenth);
            return Math.Abs((padded.HorizontalSpan * share) - bare.HorizontalSpan) < PlottablePlacementCases.Tolerance
                && Math.Abs((padded.VerticalSpan * share) - bare.VerticalSpan) < PlottablePlacementCases.Tolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
