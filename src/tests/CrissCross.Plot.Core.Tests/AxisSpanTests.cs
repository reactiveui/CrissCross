// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks which part of a span the mouse is over.</summary>
public sealed class AxisSpanTests
{
    /// <summary>The settings and the places the mouse is over decide the result.</summary>
    /// <param name="resizable">Whether the span can be resized.</param>
    /// <param name="draggable">Whether the span can be dragged.</param>
    /// <param name="overEdge1">Whether the mouse is over the first edge.</param>
    /// <param name="overEdge2">Whether the mouse is over the second edge.</param>
    /// <param name="overBody">Whether the mouse overlaps the span.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MatrixDataSource]
    public async Task HitTest_EdgesWinOverTheBody(
        [Matrix(true, false)] bool resizable,
        [Matrix(true, false)] bool draggable,
        [Matrix(true, false)] bool overEdge1,
        [Matrix(true, false)] bool overEdge2,
        [Matrix(true, false)] bool overBody)
    {
        HorizontalSpan span = new() { IsResizable = resizable, IsDraggable = draggable };
        Coordinates mouse = new(1, 1);
        CoordinateRange range = new(0, 1);

        var actual = AxisSpans.HitTest(span, mouse, range, overEdge1, overEdge2, overBody);

        var edge1 = resizable && overEdge1;
        var edge2 = resizable && !edge1 && overEdge2;
        using (Assert.Multiple())
        {
            await Assert.That(actual is not null).IsEqualTo(edge1 || edge2 || (draggable && overBody));
            if (actual is not null)
            {
                await Assert.That(actual.ResizeEdge1).IsEqualTo(edge1);
                await Assert.That(actual.ResizeEdge2).IsEqualTo(edge2);
                await Assert.That(actual.Span).IsSameReferenceAs(span);
                await Assert.That(actual.MouseStart).IsEqualTo(mouse);
                await Assert.That(actual.OriginalRange).IsEqualTo(range);
            }
        }
    }
}
