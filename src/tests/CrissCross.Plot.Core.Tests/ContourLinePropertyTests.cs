// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using static CrissCross.Plot.Core.Tests.GridContourCases;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ContourLine</c>.</summary>
public sealed partial class ContourLinePropertyTests
{
    /// <summary>Checks lines are whole: each one is a loop, or runs between the sides of the grid.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Contours_AreNotCutShort() =>
        await Assert.That(static () => GridContourCases.Grids.Sample(static input =>
        {
            var rows = input.Second.Length / input.First;
            foreach (var contour in GetContours(input, isOrdered: true))
            {
                var points = contour.Path.Points;
                var first = points[0];
                var last = points[^1];
                var isLoop = first == last;
                if (!isLoop && (!IsOnSide(first) || !IsOnSide(last) || first.X > last.X))
                {
                    return false;
                }

                if (isLoop && Array.Exists([.. points], point => point.Y > first.Y))
                {
                    return false;
                }
            }

            return true;

            bool IsOnSide(Coordinates point) => point.X <= 0 || point.Y <= 0 || point.X >= input.First - 1 || point.Y >= rows - 1;
        })).ThrowsNothing();
}
