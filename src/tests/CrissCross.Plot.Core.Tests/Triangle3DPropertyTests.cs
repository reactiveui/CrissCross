// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Triangulation;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Triangle3D</c>.</summary>
public sealed partial class Triangle3DPropertyTests
{
    /// <summary>Checks a triangle lists its corners, and needs some.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Triangles_ListTheirCorners()
    {
        var number = Gen.Int[-DrawingOptionCases.Maximum, DrawingOptionCases.Maximum];

        var checks = PropertyCheck.Holds(Gen.Select(number, number, number, Drawn.Of).Array[1, DrawingOptionCases.Maximum], static input =>
        {
            var points = Array.ConvertAll(input, static p => new Coordinates3d(p.First, p.Second, p.Third));
            var triangle = new Triangle3D(0, points);
            var corners = triangle.GetPoints2d();
            var lowest = double.PositiveInfinity;
            var highest = double.NegativeInfinity;
            foreach (var point in points)
            {
                lowest = Math.Min(lowest, point.Z);
                highest = Math.Max(highest, point.Z);
            }

            return corners.Length == points.Length && corners[0] == points[0].Coordinates2d() && triangle.Path.Close
                && Exactly.Same(triangle.MinZ, lowest) && Exactly.Same(triangle.MaxZ, highest);
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(static () => new Triangle3D(0, null!).GetPoints2d()).Throws<InvalidOperationException>();
        await Assert.That(static () => new Triangle3D(0, []).MinZ).Throws<InvalidOperationException>();
    }
}
