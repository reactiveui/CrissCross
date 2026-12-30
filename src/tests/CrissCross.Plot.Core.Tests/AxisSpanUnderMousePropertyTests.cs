// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks what a mouse drag on a span does is told from the edges it holds.</summary>
public sealed partial class AxisSpanUnderMousePropertyTests
{
    /// <summary>Checks a held edge resizes in the direction of the span, and no held edge moves it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HeldEdges_DecideBetweenMovingAndResizing()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (first, second, upright) = input;
            IAxisSpan span = upright ? new VerticalSpan() : new HorizontalSpan();
            AxisSpanUnderMouse held = new() { Span = span, MouseStart = default, OriginalRange = default, ResizeEdge1 = first, ResizeEdge2 = second };
            var resizing = first || second;
            return held.ResizeEdge1 == first && held.ResizeEdge2 == second
                && held.IsResizing == resizing && held.IsMoving != resizing
                && held.IsResizingVertically == (resizing && upright)
                && held.IsResizingHorizontally == (resizing && !upright);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
