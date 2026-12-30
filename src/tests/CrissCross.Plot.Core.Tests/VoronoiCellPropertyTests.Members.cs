// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Triangulation;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>VoronoiCell</c>.</summary>
public sealed partial class VoronoiCellPropertyTests
{
    /// <summary>Checks a cell keeps its number, and its path goes round its points flattened.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IndexAndPath_FollowThePoints()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Whole, Whole, static (a, b) => new Coordinates(a, b)), static input =>
        {
            Coordinates3d[] points = [new(input.X, input.Y, 1), new(input.X + 1, input.Y, Two), new(input.X, input.Y + 1, Three)];
            var cell = new VoronoiCell(Five, points);
            var path = cell.Path;
            return cell.Index == Five && path.Points.Count == Three && path.Points[0].Equals(input) && path.Points[Two].Equals(new(input.X, input.Y + 1));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
