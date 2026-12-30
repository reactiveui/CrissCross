// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables.Interactive;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the handles on the points of a line.</summary>
public sealed class LineEndpointHandlesTests
{
    /// <summary>Where the line ends.</summary>
    private const double LineEnd = 10;

    /// <summary>A handle that no line has.</summary>
    private const int Unknown = 5;

    /// <summary>An item that owns the handles.</summary>
    private static readonly InteractiveLineSegment _parent = new();

    /// <summary>The point inside is picked; outside both there is nothing.</summary>
    /// <param name="left">The left of the rectangle, which is two units wide.</param>
    /// <param name="expected">The handle index, or -1 for none.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(-1D, LineEndpointHandles.FirstPoint)]
    [Arguments(9D, LineEndpointHandles.SecondPoint)]
    [Arguments(4D, -1)]
    public async Task Find_PicksThePointInside(double left, int expected)
    {
        var line = CreateLine();

        var handle = LineEndpointHandles.Find(_parent, Cursor.Hand, line, new(left, left + 1 + 1, -1, 1));

        await Assert.That(handle?.Index ?? -1).IsEqualTo(expected);
    }

    /// <summary>A rectangle that holds both points gives the first.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Find_BothInside_PicksTheFirst()
    {
        var handle = LineEndpointHandles.Find(_parent, Cursor.Hand, CreateLine(), new(-1, LineEnd + 1, -1, 1));

        await Assert.That(handle!.Index).IsEqualTo(LineEndpointHandles.FirstPoint);
    }

    /// <summary>Only the point of the handle moves, and an unknown handle moves neither.</summary>
    /// <param name="index">The handle.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(LineEndpointHandles.FirstPoint)]
    [Arguments(LineEndpointHandles.SecondPoint)]
    [Arguments(Unknown)]
    public async Task Move_MovesOnlyItsPoint(int index)
    {
        var line = CreateLine();
        var first = line.Point1;
        var second = line.Point2;
        Coordinates target = new(1, 1);

        LineEndpointHandles.Move(line, index, target);

        using (Assert.Multiple())
        {
            await Assert.That(line.Point1).IsEqualTo(index == LineEndpointHandles.FirstPoint ? target : first);
            await Assert.That(line.Point2).IsEqualTo(index == LineEndpointHandles.SecondPoint ? target : second);
        }
    }

    /// <summary>Makes a line along the horizontal axis.</summary>
    /// <returns>The line.</returns>
    private static MutableCoordinateLine CreateLine() => new() { Point1 = new(0, 0), Point2 = new(LineEnd, 0) };
}
