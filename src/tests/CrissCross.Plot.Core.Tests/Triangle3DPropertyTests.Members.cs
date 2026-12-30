// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Triangulation;
using CrissCross.Tests;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Triangle3D</c>.</summary>
public sealed partial class Triangle3DPropertyTests
{
    /// <summary>Checks triangles are equal exactly when their number and points are the same.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IndexAndPoints_DecideEquality()
    {
        var checks = PropertyCheck.Holds(Count, static input =>
        {
            Coordinates3d[] points = [new(0, 0, 0), new(1, 0, 0), new(0, 1, input)];
            var triangle = new Triangle3D(input, points);
            return triangle.Index == input && ReferenceEquals(triangle.Points, points) && triangle == new Triangle3D(input, points)
                && triangle != new Triangle3D(input + 1, points);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
