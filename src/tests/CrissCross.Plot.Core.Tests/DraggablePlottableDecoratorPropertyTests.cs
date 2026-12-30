// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>DraggablePlottableDecorator</c>.</summary>
public sealed partial class DraggablePlottableDecoratorPropertyTests
{
    /// <summary>Checks dragging moves every draggable kind of item by the distance dragged, however many steps the drag takes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dragging_MovesByTheDistanceDragged()
    {
        var point = Gen.Select(Gen.Int[-DecoratorCases.Largest, DecoratorCases.Largest], Gen.Int[-DecoratorCases.Largest, DecoratorCases.Largest], Drawn.Of);
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, DecoratorCases.Kinds - 1], point, point, point, Drawn.Of), static input =>
        {
            var (kind, start, middle, end) = input;
            using var plot = new Plot();
            var item = DecoratorCases.Add(plot, kind);
            using var wrapper = new DraggablePlottableDecorator(item);
            var before = item.GetAxisLimits();
            wrapper.StartDrag(new(start.First, start.Second));
            wrapper.DragTo(new(middle.First, middle.Second));
            wrapper.DragTo(new(end.First, end.Second));
            var after = item.GetAxisLimits();
            var across = end.First - start.First;
            var up = end.Second - start.Second;
            return Math.Abs(after.Left - before.Left - across) < DecoratorCases.Tolerance
                && Math.Abs(after.Right - before.Right - across) < DecoratorCases.Tolerance
                && Math.Abs(after.Bottom - before.Bottom - up) < DecoratorCases.Tolerance
                && Math.Abs(after.Top - before.Top - up) < DecoratorCases.Tolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(static () =>
        {
            using var plot = new Plot();
            return new DraggablePlottableDecorator(plot.Add.HorizontalLine(0));
        }).Throws<ArgumentOutOfRangeException>();
    }
}
