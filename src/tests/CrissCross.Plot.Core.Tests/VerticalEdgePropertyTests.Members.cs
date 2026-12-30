// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Triangulation;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>VerticalEdge</c>.</summary>
public sealed partial class VerticalEdgePropertyTests
{
    /// <summary>Checks an upright edge keeps its first corner and finds where between its two corners a height lies.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FirstAndInterpolate_FindWhereTheHeightCrosses()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[-Reach, Reach], Gen.Int[1, Reach], Gen.Int[0, Four], static (a, b, c) => new Coordinates(a + (b * c / Quarters), b)), static input =>
        {
            var height = input.Y;
            var low = input.X - (height * OneHalf);
            Coordinates3d[][] cells = [[new(Three, low, low)], [new(Three, low + height, low + height)]];
            var edge = new VerticalEdge(new(0, 0));
            var found = edge.Interpolate(new(cells), input.X);
            return edge.First == new Vertex(0, 0) && Exactly.Same(found.X, Three) && Math.Abs(found.Y - input.X) < Near;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
