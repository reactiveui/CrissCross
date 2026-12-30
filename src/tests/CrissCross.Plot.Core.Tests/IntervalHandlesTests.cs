// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables.Interactive;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the handles of an item that covers an interval.</summary>
public sealed class IntervalHandlesTests
{
    /// <summary>A position inside the interval from 2 to 6.</summary>
    private const double Inside = 3;

    /// <summary>An item that owns the handles.</summary>
    private static readonly InteractiveVerticalSpan _parent = new();

    /// <summary>The interval, given backwards.</summary>
    private static readonly IntervalEdges _interval = new(6, 2);

    /// <summary>The first edge wins, then the second, then the body; outside there is nothing.</summary>
    /// <param name="overFirst">Whether the pointer is over the first edge.</param>
    /// <param name="overSecond">Whether the pointer is over the second edge.</param>
    /// <param name="position">The pointer position.</param>
    /// <param name="expected">The handle index, or -1 for none.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true, true, Inside, IntervalHandles.FirstEdge)]
    [Arguments(true, false, 100D, IntervalHandles.FirstEdge)]
    [Arguments(false, true, Inside, IntervalHandles.SecondEdge)]
    [Arguments(false, false, Inside, IntervalHandles.Body)]
    [Arguments(false, false, 2D, IntervalHandles.Body)]
    [Arguments(false, false, 6D, IntervalHandles.Body)]
    [Arguments(false, false, 1D, -1)]
    [Arguments(false, false, 7D, -1)]
    public async Task Find_PicksTheHandle(bool overFirst, bool overSecond, double position, int expected)
    {
        var handle = IntervalHandles.Find(_parent, new(overFirst, overSecond, position), _interval, Cursor.SizeWestEast, Cursor.SizeAll);

        using (Assert.Multiple())
        {
            await Assert.That(handle?.Index ?? -1).IsEqualTo(expected);
            if (handle is not null)
            {
                await Assert.That(handle.Parent).IsSameReferenceAs(_parent);
                await Assert.That(handle.Cursor).IsEqualTo(expected == IntervalHandles.Body ? Cursor.SizeAll : Cursor.SizeWestEast);
            }
        }
    }

    /// <summary>Moving an edge changes that edge; moving the body centers it; an unknown handle changes nothing.</summary>
    /// <param name="handle">The handle moved.</param>
    /// <param name="first">The expected first edge.</param>
    /// <param name="second">The expected second edge.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(IntervalHandles.FirstEdge, 10D, 2D)]
    [Arguments(IntervalHandles.SecondEdge, 6D, 10D)]
    [Arguments(IntervalHandles.Body, 8D, 12D)]
    [Arguments(7, 6D, 2D)]
    public async Task Move_ChangesTheHandlePart(int handle, double first, double second)
    {
        const double Position = 10;
        IntervalEdges expected = new(first, second);

        await Assert.That(IntervalHandles.Move(handle, _interval, Position)).IsEqualTo(expected);
    }
}
