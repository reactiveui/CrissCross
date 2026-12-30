// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Handles</c>.</summary>
public sealed class HandlesPropertyTests
{
    /// <summary>Checks handles of trend lines and rectangles at places they cross and places they miss.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InteractiveShapes_FindTheirHandles()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, SharedBranchContractCases.Most], Gen.Bool, Drawn.Of), static input =>
        {
            var (size, rising) = input;
            using var plot = new Plot();
            var reach = size * SharedBranchContractCases.Side;
            var from = rising ? -reach : reach;
            CoordinateLine steep = new(0, from, size, -from);
            var line = plot.Add.InteractiveTrendLine(steep);
            var quarter = size * SharedBranchContractCases.Quarter;
            var threeQuarters = size - quarter;
            CoordinateRect middle = new(quarter, threeQuarters, -1, 1);
            var body = line.GetHandle(middle);
            CoordinateRect square = new(0, size, 0, size);
            var rect = plot.Add.InteractiveRectangle(square);
            CoordinateRect over = new(-1, 1, reach, reach + 1);
            CoordinateRect overMiddle = new(quarter, threeQuarters, reach, reach + 1);
            return body is not null && rect.GetHandle(over) is null && rect.GetHandle(overMiddle) is null;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
