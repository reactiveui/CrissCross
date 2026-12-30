// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables.Interactive;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>InteractiveVerticalLine</c>.</summary>
public sealed partial class InteractiveVerticalLinePropertyTests
{
    /// <summary>Checks a <c>InteractiveVerticalLine</c> is held anywhere along its position, and dragged to another one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetHandleAndMoveHandleAndPressHandleAndReleaseHandle_FollowThePointer()
    {
        var checks = HandleCases.Holds(static s =>
        {
            var item = new InteractiveVerticalLine { X = s.X1 };
            var held = HandleCases.IndexAt(item, s.X1, s.ToY) == 0 && item.GetHandle(HandleCases.Elsewhere()) is null;
            var dragged = HandleCases.Drag(item, s.X1, s.Y1, s.To) && HandleCases.Same(item.X, s.ToX);
            item.IsVisible = false;
            return held && dragged && HandleCases.IndexAt(item, s.ToX, s.ToY) < 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
