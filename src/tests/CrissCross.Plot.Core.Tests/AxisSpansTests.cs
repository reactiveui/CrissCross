// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests what the pointer holds on a span.</summary>
public sealed class AxisSpansTests
{
    /// <summary>Verifies the first edge wins over the second and the body.</summary>
    /// <param name="overFirst">Whether the pointer is over the first edge.</param>
    /// <param name="overSecond">Whether the pointer is over the second edge.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true, true)]
    [Arguments(true, false)]
    [Arguments(false, true)]
    [Arguments(false, false)]
    public async Task HitTest_PrefersTheFirstEdge(bool overFirst, bool overSecond)
    {
        var span = new HorizontalSpan { IsResizable = true, IsDraggable = true };

        var held = AxisSpans.HitTest(span, Coordinates.Origin, new(0, 1), overFirst, overSecond, overBody: true);

        using (Assert.Multiple())
        {
            await Assert.That(held!.ResizeEdge1).IsEqualTo(overFirst);
            await Assert.That(held!.ResizeEdge2).IsEqualTo(!overFirst && overSecond);
        }
    }

    /// <summary>Verifies a fixed span holds nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HitTest_FixedSpan_HoldsNothing()
    {
        var span = new HorizontalSpan { IsResizable = false, IsDraggable = false };

        var held = AxisSpans.HitTest(span, Coordinates.Origin, new(0, 1), overEdge1: true, overEdge2: true, overBody: true);

        await Assert.That(held).IsNull();
    }

    /// <summary>Verifies absent arguments are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AbsentArguments_Throw()
    {
        using (Assert.Multiple())
        {
            await Assert.That(static () => AxisSpans.HitTest(null!, default, new(0, 1), false, false, false)).Throws<ArgumentNullException>();
            await Assert.That(static () => AxisSpans.Draw(null!, default, new(), new())).Throws<ArgumentNullException>();
        }
    }
}
