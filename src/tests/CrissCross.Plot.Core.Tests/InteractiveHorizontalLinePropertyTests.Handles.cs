// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables.Interactive;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>InteractiveHorizontalLine</c>.</summary>
public sealed partial class InteractiveHorizontalLinePropertyTests
{
    /// <summary>Half the width and height of the view.</summary>
    private const int View = 10;

    /// <summary>Moves a whole number off the edge of the view.</summary>
    private const double Nudge = 0.5;

    /// <summary>The width of each drawing.</summary>
    private const int Width = 320;

    /// <summary>The height of each drawing.</summary>
    private const int Height = 240;

    /// <summary>Makes a position in or out of view, which never sits on the edge of it.</summary>
    private static readonly Gen<double> _positions = Gen.Int[-View - View, View + View - 1].Select(static value => value + Nudge);

    /// <summary>Checks a <c>InteractiveHorizontalLine</c> is held anywhere along its height, and dragged to another height.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetHandleAndMoveHandleAndPressHandleAndReleaseHandle_FollowThePointer()
    {
        var checks = HandleCases.Holds(static s =>
        {
            var item = new InteractiveHorizontalLine { Y = s.Y1 };
            var held = HandleCases.IndexAt(item, s.ToX, s.Y1) == 0 && item.GetHandle(HandleCases.Elsewhere()) is null;
            var dragged = HandleCases.Drag(item, s.X1, s.Y1, s.To) && HandleCases.Same(item.Y, s.ToY);
            item.IsVisible = false;
            return held && dragged && HandleCases.IndexAt(item, s.ToX, s.ToY) < 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a draggable level line follows the pointer, and is drawn only while it is in view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InteractiveHorizontalLine_FollowsThePointer()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(_positions, _positions, Drawn.Of), static input =>
        {
            var (from, to) = input;
            using var plot = new Plot();
            var line = plot.Add.InteractiveHorizontalLine(from);
            var handle = line.GetHandle(new(-1, 1, from - 1, from + 1));
            var missed = line.GetHandle(new(-1, 1, from + 1, from + View));
            if (handle is not { } grabbed || missed is not null)
            {
                return false;
            }

            line.PressHandle(grabbed);
            line.MoveHandle(grabbed, new(0, to));
            line.ReleaseHandle(grabbed);
            var moved = Exactly.Same(line.Y, to) && grabbed.Cursor == line.Cursor;
            var drawn = Render(target => _ = target.Add.InteractiveHorizontalLine(to));
            var hidden = Render(target => target.Add.InteractiveHorizontalLine(to).IsVisible = false);
            line.IsVisible = false;
            return moved && line.GetHandle(new(-1, 1, to - 1, to + 1)) is null && !Same(drawn, hidden) == Math.Abs(to) < View;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Draws a plot of a fixed view.</summary>
    /// <param name="fill">Adds what to draw.</param>
    /// <returns>The drawing.</returns>
    private static byte[] Render(Action<Plot> fill)
    {
        using var plot = new Plot();
        fill(plot);
        plot.Axes.SetLimits(-View, View, -View, View);
        return plot.GetImage(Width, Height).GetImageBytes();
    }

    /// <summary>Checks two drawings are the same.</summary>
    /// <param name="first">One drawing.</param>
    /// <param name="second">The other drawing.</param>
    /// <returns>Whether every byte matches.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static bool Same(byte[] first, byte[] second) => first.AsSpan().SequenceEqual(second);
}
