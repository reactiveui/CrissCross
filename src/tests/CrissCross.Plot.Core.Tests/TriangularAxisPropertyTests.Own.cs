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
    /// <summary>Checks the two directions draw different triangles, and the grid takes its style.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClockwiseAndGridLineStyle_ShapeTheTriangle()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Bool, static input =>
        {
            using var plot = new Plot();
            using var other = new Plot();
            var axis = plot.Add.TriangularAxis(input);
            var mirrored = other.Add.TriangularAxis(!input);
            var first = OwnCases.Bytes(plot);
            var differs = !first.AsSpan().SequenceEqual(OwnCases.Bytes(other));
            axis.GridLineStyle.Color = Colors.Red;
            return axis.Clockwise == input && mirrored.Clockwise != input && differs && !OwnCases.Bytes(plot).AsSpan().SequenceEqual(first);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
