// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>TriangularAxisEdge</c>.</summary>
public sealed partial class TriangularAxisEdgePropertyTests
{
    /// <summary>Checks an edge of a triangular axis takes a title and a color, and places fractions along its line.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task TriangularEdges_CarryTitleColorAndPositions()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Bool, Gen.Int[0, 1 + 1], Gen.UInt, Gen.Double.Unit, Drawn.Of), static input =>
        {
            var (clockwise, which, argb, fraction) = input;
            var edge = which switch
            {
                0 => TriangularAxisEdge.Left(clockwise),
                1 => TriangularAxisEdge.Right(clockwise),
                _ => TriangularAxisEdge.Bottom(clockwise),
            };
            var plain = new TriangularAxisEdge(edge.Line);
            edge.Title("first");
            var titled = edge.LabelText == "first";
            var color = Color.FromARGB(argb);
            edge.Title("second", color);
            var colored = edge.LabelText == "second" && edge.LabelStyle.ForeColor == color;
            edge.Color(color);
            var point = edge.GetCoordinates(fraction);
            return titled && colored
                && plain.Start == edge.Start && plain.End == edge.End
                && edge.EdgeLineStyle.Color == color && edge.TickMarkStyle.Color == color && edge.TickLabelStyle.ForeColor == color
                && edge.Ticks.Count > 0
                && GeometryModelCases.Near(TriangularAxisEdge.AxisLimits.Top, TriangularAxisEdge.MaxY)
                && GeometryModelCases.Near(point.X, edge.Start.X + ((edge.End.X - edge.Start.X) * fraction))
                && point.Y >= 0 && point.Y <= TriangularAxisEdge.MaxY + GeometryModelCases.Tolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
