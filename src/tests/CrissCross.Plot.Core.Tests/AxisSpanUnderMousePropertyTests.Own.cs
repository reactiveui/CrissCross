// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>AxisSpanUnderMouse</c>.</summary>
public sealed partial class AxisSpanUnderMousePropertyTests
{
    /// <summary>Checks dragging the found span moves it as far as the pointer moved.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DragTo_AsksItsSpanToMove()
    {
        var checks = PropertyCheck.Holds(OwnCases.Drags(), static input =>
        {
            var span = new HorizontalSpan { X1 = input.Low, X2 = input.Low + input.Size, IsDraggable = true };
            var inside = input.Low + (input.Size * OneHalf);
            var under = span.UnderMouse(OwnCases.At(inside, 0));
            under!.DragTo(new(inside + input.Shift, 0));
            return ReferenceEquals(under.Span, span) && Math.Abs(span.X1 - (input.Low + input.Shift)) < Near;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
