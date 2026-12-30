// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables.Interactive;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>InteractiveTrendLine</c>.</summary>
public sealed partial class InteractiveTrendLinePropertyTests
{
    /// <summary>Checks a <c>InteractiveTrendLine</c> is held by its points or anywhere on the endless line through them, by the nearer point.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetHandleAndMoveHandleAndPressHandleAndReleaseHandle_FollowThePointer()
    {
        var checks = HandleCases.Holds(static s =>
        {
            var item = new InteractiveTrendLine { Line = new(s.X1, s.Y1, s.X2, s.Y2) };
            var beyondFirst = HandleCases.IndexAt(item, s.X1 + s.X1 - s.X2, s.Y1 + s.Y1 - s.Y2);
            var beyondSecond = HandleCases.IndexAt(item, s.X2 + s.X2 - s.X1, s.Y2 + s.Y2 - s.Y1);
            var held = HandleCases.IndexAt(item, s.X1, s.Y1) == 0 && HandleCases.IndexAt(item, s.X2, s.Y2) == 1 && beyondFirst == 0 && beyondSecond == 1;
            var first = HandleCases.Drag(item, s.X1, s.Y1, s.To)
                && HandleCases.Same(item.Line.X1, s.ToX)
                && HandleCases.Same(item.Line.Y1, s.ToY)
                && HandleCases.Same(item.Line.X2, s.X2);
            item.Line = new(s.X1, s.Y1, s.X2, s.Y2);
            var second = HandleCases.Drag(item, s.X2, s.Y2, s.To)
                && HandleCases.Same(item.Line.X2, s.ToX)
                && HandleCases.Same(item.Line.Y2, s.ToY)
                && HandleCases.Same(item.Line.X1, s.X1);
            item.IsVisible = false;
            return held && first && second && HandleCases.IndexAt(item, s.X1, s.Y1) < 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
