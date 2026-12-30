// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>RectangularGrid</c>.</summary>
public sealed partial class RectangularGridPropertyTests
{
    /// <summary>Checks listing gives every cell, along each row in turn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetEnumerator_ListsTheCellsRowByRow()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, Six], Gen.Int[1, Six], static (rows, columns) => new Pixel(rows, columns)), static input =>
        {
            var rows = (int)input.X;
            var columns = (int)input.Y;
            var grid = new RectangularGrid<int>(rows, columns);
            for (var i = 0; i < rows * columns; i++)
            {
                grid[i / columns, i % columns] = i;
            }

            var next = 0;
            var right = true;
            foreach (var cell in grid)
            {
                right &= cell == next;
                next++;
            }

            return right && next == rows * columns;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
