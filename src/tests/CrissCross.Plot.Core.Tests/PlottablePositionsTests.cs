// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests reading and moving the position of an item.</summary>
public sealed class PlottablePositionsTests
{
    /// <summary>The length of the arrow on both axes.</summary>
    private const int Length = 3;

    /// <summary>Verifies an item without a position has no accessors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Find_NoPosition_GivesNothing()
    {
        using var plot = new Plot();

        var accessors = PlottablePositions.Find(plot.Add.HorizontalLine(1));

        await Assert.That(accessors).IsNull();
    }

    /// <summary>Verifies an arrow keeps its shape as it moves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Find_Arrow_MovesBothEnds()
    {
        using var plot = new Plot();
        var arrow = plot.Add.Arrow(Coordinates.Origin, new(Length, Length));

        PlottablePositions.Find(arrow)!.Value.Set(new(1, 1));

        using (Assert.Multiple())
        {
            await Assert.That(arrow.Base).IsEqualTo(new(1, 1));
            await Assert.That(arrow.Tip).IsEqualTo(new(Length + 1, Length + 1));
        }
    }
}
