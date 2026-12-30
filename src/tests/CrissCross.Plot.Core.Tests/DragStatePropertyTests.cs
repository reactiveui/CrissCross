// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="DragState"/> through the decorator that changes it.</summary>
public sealed class DragStatePropertyTests
{
    /// <summary>The most drags or moves.</summary>
    private const int Most = 5;

    /// <summary>Checks every move of a drag is measured from where that drag began.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DragTo_MovesFromWhereTheDragBegan()
    {
        var coordinate = Gen.Int[-99, 99];
        var place = Gen.Select(coordinate, coordinate, Drawn.Of);
        var drags = Gen.Select(place, place.Array[1, Most], Drawn.Of).Array[1, Most];

        var checks = PropertyCheck.Holds(drags, static run =>
        {
            using var plot = new Plot();
            var marker = plot.Add.Marker(0, 0);
            using var drag = new DraggablePlottableDecorator(marker);
            return Array.TrueForAll(run, one =>
            {
                var (from, moves) = one;
                var state = new DragState(new(from.First, from.Second), marker.Location);
                drag.StartDrag(state.DragFrom);
                return Array.TrueForAll(moves, move =>
                {
                    drag.DragTo(new(move.First, move.Second));
                    return marker.Location == state.BeforeDrag.WithDelta(move.First - state.DragFrom.X, move.Second - state.DragFrom.Y);
                });
            });
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
