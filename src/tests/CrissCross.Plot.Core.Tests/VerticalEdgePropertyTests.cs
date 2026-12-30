// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Triangulation;
using CrissCross.Tests;
using CsCheck;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>VerticalEdge</c>.</summary>
public sealed partial class VerticalEdgePropertyTests
{
    /// <summary>Checks two contour edges are the same exactly when they start at the same place and run the same way.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Edges_CompareByPlaceAndDirection()
    {
        var number = Gen.Int[0, 2];

        var checks = PropertyCheck.Holds(Gen.Select(number, number, number, number, Drawn.Of), static input =>
        {
            var (i, j, m, n) = input;
            var level = new HorizontalEdge(new(i, j));
            var upright = new VerticalEdge(new(i, j));
            var same = Drawn.Of(i, j) == Drawn.Of(m, n);
            HorizontalEdge otherLevel = new(new(m, n));
            VerticalEdge otherUpright = new(new(m, n));
            return level.Equals(otherLevel) == same && upright.Equals(otherUpright) == same && !level.Equals(upright) && !upright.Equals(level)
                && (!same || (level.GetHashCode() == otherLevel.GetHashCode() && upright.GetHashCode() == otherUpright.GetHashCode()));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
