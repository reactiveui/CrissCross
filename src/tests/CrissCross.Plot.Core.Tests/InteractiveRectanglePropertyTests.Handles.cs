// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables.Interactive;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>InteractiveRectangle</c>.</summary>
public sealed partial class InteractiveRectanglePropertyTests
{
    /// <summary>Checks a <c>InteractiveRectangle</c> is held by each side or inside, and dragging moves that side or the whole.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetHandleAndMoveHandleAndPressHandleAndReleaseHandle_FollowThePointer()
    {
        var checks = HandleCases.Holds(static s =>
        {
            var item = new InteractiveRectangle { X1 = s.X1, X2 = s.X2, Y1 = s.Y1, Y2 = s.Y2 };
            var rect = item.Rect;
            var held = HandleCases.IndexAt(item, s.X1, s.MiddleY) == 0 && HandleCases.IndexAt(item, s.MiddleX, s.Y1) == 1
                && HandleCases.IndexAt(item, s.X2, s.MiddleY) == HandleCases.Third && HandleCases.IndexAt(item, s.MiddleX, s.Y2) == HandleCases.Fourth
                && HandleCases.IndexAt(item, s.MiddleX, s.MiddleY) == HandleCases.Fifth && item.GetHandle(HandleCases.Elsewhere()) is null

                && HandleCases.Same(item.XMin, rect.Left)
                && HandleCases.Same(item.XMax, rect.Right)
                && HandleCases.Same(item.YMin, Math.Min(s.Y1, s.Y2))
                && HandleCases.Same(item.YMax, Math.Max(s.Y1, s.Y2));
            var side = HandleCases.Drag(item, s.X1, s.MiddleY, s.To) && HandleCases.Same(item.X1, s.ToX) && HandleCases.Same(item.X2, s.X2) && HandleCases.Same(item.Y1, s.Y1);
            item.X1 = s.X1;
            side &= HandleCases.Drag(item, s.X2, s.MiddleY, s.To) && HandleCases.Same(item.X2, s.ToX) && HandleCases.Same(item.X1, s.X1);
            item.X2 = s.X2;
            side &= HandleCases.Drag(item, s.MiddleX, s.Y1, s.To) && HandleCases.Same(item.Y1, s.ToY) && HandleCases.Same(item.Y2, s.Y2) && HandleCases.Same(item.X1, s.X1);
            item.Y1 = s.Y1;
            side &= HandleCases.Drag(item, s.MiddleX, s.Y2, s.To) && HandleCases.Same(item.Y2, s.ToY) && HandleCases.Same(item.Y1, s.Y1);
            item.Y2 = s.Y2;
            var whole = HandleCases.Drag(item, s.MiddleX, s.MiddleY, s.To) && HandleCases.Same(item.XMax - item.XMin, Math.Abs(s.X2 - s.X1))
                && HandleCases.Same(item.YMax - item.YMin, Math.Abs(s.Y2 - s.Y1)) && HandleCases.Same(item.Rect.Center.X, s.ToX) && HandleCases.Same(item.Rect.Center.Y, s.ToY);
            item.IsVisible = false;
            return held && side && whole && HandleCases.IndexAt(item, s.ToX, s.ToY) < 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
