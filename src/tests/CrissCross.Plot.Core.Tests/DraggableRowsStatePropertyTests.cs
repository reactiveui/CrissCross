// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.MultiplotLayouts;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="DraggableRowsState"/> through the rows that hold it.</summary>
public sealed class DraggableRowsStatePropertyTests
{
    /// <summary>The height of the figure.</summary>
    private const float Height = 600;

    /// <summary>The width of the figure.</summary>
    private const float Width = 400;

    /// <summary>The share of the height above the divider of two equal rows.</summary>
    private const float HalfWay = 0.5F;

    /// <summary>Checks the divider between two rows follows the figure down.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Divider_IsMeasuredFromTheLastFigureTop()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, 100], Gen.Int[0, 100], Drawn.Of), static run =>
        {
            using Plot first = new();
            using Plot second = new();
            SubplotCollection subplots = new();
            subplots.Add(first);
            subplots.Add(second);
            var rows = new DraggableRows();
            _ = rows.GetSubplotRectangles(subplots, new(0, Width, run.First + Height, run.First));
            _ = rows.GetSubplotRectangles(subplots, new(0, Width, run.Second + Height, run.Second));
            var state = new DraggableRowsState(run.Second);
            return rows.GetDivider(state.FigureTop + (Height * HalfWay)) == 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
