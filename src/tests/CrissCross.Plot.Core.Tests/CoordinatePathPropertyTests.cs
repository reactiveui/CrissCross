// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>CoordinatePath</c>.</summary>
public sealed partial class CoordinatePathPropertyTests
{
    /// <summary>Checks a path keeps its points and whether it is closed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Paths_KeepPointsAndClosing()
    {
        var checks = PropertyCheck.Holds(CatalogueCases.Numbers, static input =>
        {
            Coordinates[] points = [new(input.First, input.Second), new(input.Third, input.Fourth)];
            List<Coordinates> list = [.. points];
            var closed = CoordinatePath.Closed(points);
            var open = CoordinatePath.Open(points);
            var closedCopy = CoordinatePath.Closed(list);
            var openCopy = CoordinatePath.Open(list);
            return closed.Close && !open.Close && closedCopy.Close && !openCopy.Close && ReferenceEquals(closed.Points, points)
                && closedCopy.Points.SequenceEqual(points) && openCopy.Points.SequenceEqual(points);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
