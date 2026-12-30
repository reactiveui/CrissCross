// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables.Interactive;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>InteractiveVerticalSpan</c>.</summary>
public sealed partial class InteractiveVerticalSpanPropertyTests
{
    /// <summary>Checks a <c>InteractiveVerticalSpan</c> is held by either edge or between them, and dragging moves that part alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetHandleAndMoveHandleAndPressHandleAndReleaseHandle_FollowThePointer()
    {
        var checks = HandleCases.Holds(static s =>
        {
            var item = new InteractiveVerticalSpan { Y1 = s.Y1, Y2 = s.Y2 };
            var held = HandleCases.IndexAt(item, s.ToX, s.Y1) == 0 && HandleCases.IndexAt(item, s.ToX, s.Y2) == HandleCases.Third
                && HandleCases.IndexAt(item, s.ToX, s.MiddleY) == 1 && item.GetHandle(HandleCases.Elsewhere()) is null
                && HandleCases.Same(item.YMin, Math.Min(s.Y1, s.Y2)) && HandleCases.Same(item.YMax, Math.Max(s.Y1, s.Y2));
            var first = HandleCases.Drag(item, s.X1, s.Y1, s.To) && HandleCases.Same(item.Y1, s.ToY) && HandleCases.Same(item.Y2, s.Y2);
            item.Y1 = s.Y1;
            var second = HandleCases.Drag(item, s.X1, s.Y2, s.To) && HandleCases.Same(item.Y1, s.Y1) && HandleCases.Same(item.Y2, s.ToY);
            item.Y2 = s.Y2;
            var whole = HandleCases.Drag(item, s.X1, s.MiddleY, s.To)
                && HandleCases.Same(item.YMax - item.YMin, Math.Abs(s.Y2 - s.Y1)) && HandleCases.Same((item.YMax + item.YMin) / (1 + 1), s.ToY);
            item.IsVisible = false;
            return held && first && second && whole && HandleCases.IndexAt(item, s.X1, s.ToY) < 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
