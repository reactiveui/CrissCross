// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>VerticalSpan</c>.</summary>
public sealed partial class VerticalSpanPropertyTests
{
    /// <summary>Checks the pointer finds a draggable span when it overlaps it, and dragging moves both edges by the same amount.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnderMouseIsUnderMouseAndDragTo_MoveTheSpan()
    {
        var checks = PropertyCheck.Holds(OwnCases.Drags(), static input =>
        {
            var span = new VerticalSpan { Y1 = input.Low, Y2 = input.Low + input.Size, IsDraggable = true };
            var inside = input.Low + (input.Size * OneHalf);
            var under = span.UnderMouse(OwnCases.At(0, inside));
            var outside = OwnCases.At(0, input.Low - input.Size);
            var right = under is not null && span.IsUnderMouse(OwnCases.At(0, inside)) && !span.IsUnderMouse(outside) && span.UnderMouse(outside) is null;
            span.DragTo(under!, new(0, inside + input.Shift));
            return right && Math.Abs(span.Y1 - (input.Low + input.Shift)) < Near && Math.Abs(span.Y2 - (input.Low + input.Size + input.Shift)) < Near;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
