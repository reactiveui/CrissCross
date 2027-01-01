// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>VerticalLine</c>.</summary>
public sealed partial class VerticalLinePropertyTests
{
    /// <summary>Checks only a draggable line whose position is inside the rectangle is under the mouse.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsUnderMouse_NeedsADraggableLineInTheRectangle()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[-Reach, Reach], Gen.Int[-Two, Two], Gen.Bool, static (at, off, draggable) => new LineCase(at, off, draggable)), static input =>
        {
            var line = new VerticalLine { X = input.At, IsDraggable = input.Draggable };
            return line.IsUnderMouse(OwnCases.At(input.At + input.Off, 0)) == (input.Draggable && input.Off == 0);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a hidden line needs nothing to draw with.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_Hidden_DrawsNothing() =>
        await Assert.That(static () => new VerticalLine { IsVisible = false }.Render(null!)).ThrowsNothing();

    /// <summary>A line's place, the pointer's distance from it and whether it drags.</summary>
    /// <param name="At">The place.</param>
    /// <param name="Off">The distance.</param>
    /// <param name="Draggable">Whether it drags.</param>
    private readonly record struct LineCase(int At, int Off, bool Draggable);
}
