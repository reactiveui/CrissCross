// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables.Interactive;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>InteractiveMarker</c>.</summary>
public sealed partial class InteractiveMarkerPropertyTests
{
    /// <summary>Checks a <c>InteractiveMarker</c> is held where it is, and dragged to another place.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetHandleAndMoveHandleAndPressHandleAndReleaseHandle_FollowThePointer()
    {
        var checks = HandleCases.Holds(static s =>
        {
            var item = new InteractiveMarker { Point = new(s.X1, s.Y1) };
            var held = HandleCases.IndexAt(item, s.X1, s.Y1) == 0 && item.GetHandle(HandleCases.Elsewhere()) is null;
            var dragged = HandleCases.Drag(item, s.X1, s.Y1, s.To) && HandleCases.Same(item.X, s.ToX) && HandleCases.Same(item.Y, s.ToY);
            item.IsVisible = false;
            return held && dragged && HandleCases.IndexAt(item, s.ToX, s.ToY) < 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
