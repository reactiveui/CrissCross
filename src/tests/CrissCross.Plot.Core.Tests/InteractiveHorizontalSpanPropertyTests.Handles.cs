// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables.Interactive;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>InteractiveHorizontalSpan</c>.</summary>
public sealed partial class InteractiveHorizontalSpanPropertyTests
{
    /// <summary>Checks a <c>InteractiveHorizontalSpan</c> is held by either edge or between them, and dragging moves that part alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetHandleAndMoveHandleAndPressHandleAndReleaseHandle_FollowThePointer()
    {
        var checks = HandleCases.Holds(static s =>
        {
            var item = new InteractiveHorizontalSpan { X1 = s.X1, X2 = s.X2 };
            var held = HandleCases.IndexAt(item, s.X1, s.ToY) == 0 && HandleCases.IndexAt(item, s.X2, s.ToY) == HandleCases.Third
                && HandleCases.IndexAt(item, s.MiddleX, s.ToY) == 1 && item.GetHandle(HandleCases.Elsewhere()) is null
                && HandleCases.Same(item.XMin, Math.Min(s.X1, s.X2)) && HandleCases.Same(item.XMax, Math.Max(s.X1, s.X2));
            var first = HandleCases.Drag(item, s.X1, s.Y1, s.To) && HandleCases.Same(item.X1, s.ToX) && HandleCases.Same(item.X2, s.X2);
            item.X1 = s.X1;
            var second = HandleCases.Drag(item, s.X2, s.Y1, s.To) && HandleCases.Same(item.X1, s.X1) && HandleCases.Same(item.X2, s.ToX);
            item.X2 = s.X2;
            var whole = HandleCases.Drag(item, s.MiddleX, s.Y1, s.To)
                && HandleCases.Same(item.XMax - item.XMin, Math.Abs(s.X2 - s.X1)) && HandleCases.Same((item.XMax + item.XMin) / (1 + 1), s.ToX);
            item.IsVisible = false;
            return held && first && second && whole && HandleCases.IndexAt(item, s.ToX, s.Y1) < 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
